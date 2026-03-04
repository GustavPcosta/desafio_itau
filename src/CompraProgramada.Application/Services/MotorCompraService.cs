using MediatR;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Domain.Interfaces.Services;
using CompraProgramada.Application.Commands.Motor;
using CompraProgramada.Domain.Exceptions;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.Domain.Interfaces.Repositories;
namespace CompraProgramada.Application.Services;

/// <summary>
/// Coração do sistema. Executa o fluxo completo de compra programada:
/// 1. Agrupa aportes dos clientes ativos (1/3 do valor mensal)
/// 2. Calcula compra consolidada (% cesta x cotação fechamento)
/// 3. Desconta residuos da custódia master
/// 4. Registra ordens de compra (lote + fracionário)
/// 5. Distribui proporcionalmente para custódias filhote
/// 6. Publica IR dedo-duro no Kafka
/// </summary>
public class MotorCompraService
{
    private readonly IClienteRepository _clientes;
    private readonly IContaGraficaRepository _contas;
    private readonly ICustodiaRepository _custodias;
    private readonly ICestaRecomendacaoRepository _cestas;
    private readonly IOrdemCompraRepository _ordens;
    private readonly IDistribuicaoRepository _distribuicoes;
    private readonly IEventoIRRepository _eventosIR;
    private readonly ICotacaoRepository _cotacoes;
    private readonly IKafkaPublisher _kafka;
    private readonly IUnitOfWork _uow;

    public MotorCompraService(
        IClienteRepository clientes, IContaGraficaRepository contas,
        ICustodiaRepository custodias, ICestaRecomendacaoRepository cestas,
        IOrdemCompraRepository ordens, IDistribuicaoRepository distribuicoes,
        IEventoIRRepository eventosIR, ICotacaoRepository cotacoes,
        IKafkaPublisher kafka, IUnitOfWork uow)
    {
        _clientes = clientes; _contas = contas; _custodias = custodias;
        _cestas = cestas; _ordens = ordens; _distribuicoes = distribuicoes;
        _eventosIR = eventosIR; _cotacoes = cotacoes; _kafka = kafka; _uow = uow;
    }

    public async Task<ExecutarCompraResult> ExecutarAsync(DateTime dataReferencia, CancellationToken ct = default)
    {
        // Pré-condições
        if (await _ordens.ExisteCompraParaDataAsync(dataReferencia.Date, ct))
            throw new DomainException("Compra já executada para esta data.", "COMPRA_JA_EXECUTADA");

        var cesta = await _cestas.ObterAtivaAsync(ct)
            ?? throw new DomainException("Nenhuma cesta ativa encontrada.", "CESTA_NAO_ENCONTRADA");

        var clientes = await _clientes.ListarAtivosAsync(ct);
        if (!clientes.Any()) return EmptyResult(dataReferencia);

        var tickers = cesta.Itens.Select(i => i.Ticker).ToList();
        var cotacoes = await _cotacoes.ObterUltimasAsync(tickers, ct);
        ValidarCotacoes(tickers, cotacoes);

        // 1. Calcular aportes
        var aportes = clientes.ToDictionary(c => c, c => c.ValorParcela);
        var totalConsolidado = aportes.Values.Sum();

        // 2. Calcular valor por ativo
        var valorPorAtivo = cesta.Itens.ToDictionary(
            i => i.Ticker,
            i => totalConsolidado * i.Percentual / 100m);

        // 3. Conta master + residuos
        var contaMaster = await _contas.ObterMasterAsync(ct)
            ?? throw new InvalidOperationException("Conta master não encontrada.");
        var saldoMaster = await _custodias.ListarMasterAsync(ct);
        var saldoDict = saldoMaster.ToDictionary(s => s.Ticker, s => s.Quantidade);

        // 4. Calcular quantidades a comprar (descontando residuos)
        var qtdNecessaria = new Dictionary<string, int>();
        var qtdDisponivel = new Dictionary<string, int>();

        foreach (var item in cesta.Itens)
        {
            var cot = cotacoes[item.Ticker].PrecoFechamento;
            var qtdBruta = (int)(valorPorAtivo[item.Ticker] / cot); // truncar
            var residuo = saldoDict.GetValueOrDefault(item.Ticker, 0);
            var aComprar = Math.Max(0, qtdBruta - residuo);
            qtdNecessaria[item.Ticker] = aComprar;
            qtdDisponivel[item.Ticker] = qtdBruta; // total (compra + residuo) para distribuição
        }

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var ordensGeradas = new List<OrdemCompra>();
            var ordensDto = new List<OrdemCompraDto>();

            // 5. Registrar ordens de compra (lote padrão + fracionário)
            foreach (var item in cesta.Itens)
            {
                var qtd = qtdNecessaria[item.Ticker];
                if (qtd <= 0) continue;

                var preco = cotacoes[item.Ticker].PrecoFechamento;
                var detalhes = new List<DetalheOrdemDto>();

                var lotes = (qtd / 100) * 100;
                var fracionario = qtd % 100;

                if (lotes > 0)
                {
                    var ordem = OrdemCompra.Criar(contaMaster.Id, item.Ticker, lotes, preco, TipoMercado.LOTE);
                    await _ordens.AdicionarAsync(ordem, ct);
                    ordensGeradas.Add(ordem);
                    detalhes.Add(new DetalheOrdemDto("LOTE", item.Ticker, lotes));

                    var custMasterLote = await _custodias.ObterOuCriarAsync(contaMaster.Id, item.Ticker, ct);
                    custMasterLote.RegistrarCompra(lotes, preco);
                    await _custodias.AtualizarAsync(custMasterLote, ct);
                }

                if (fracionario > 0)
                {
                    var tickerF = item.Ticker + "F";
                    var ordemF = OrdemCompra.Criar(contaMaster.Id, tickerF, fracionario, preco, TipoMercado.FRACIONARIO);
                    await _ordens.AdicionarAsync(ordemF, ct);
                    ordensGeradas.Add(ordemF);
                    detalhes.Add(new DetalheOrdemDto("FRACIONARIO", tickerF, fracionario));

                    var custMasterFrac = await _custodias.ObterOuCriarAsync(contaMaster.Id, item.Ticker, ct);
                    custMasterFrac.RegistrarCompra(fracionario, preco);
                    await _custodias.AtualizarAsync(custMasterFrac, ct);
                }

                ordensDto.Add(new OrdemCompraDto(item.Ticker, qtd, preco, qtd * preco, detalhes));
            }

            // 6. Distribuir para filhotes
            var distribuicoesDto = new List<DistribuicaoClienteDto>();
            var totalAportes = aportes.Values.Sum();
            var eventosIR = 0;

            // Buscar contas filhote de todos os clientes
            var clientesComContas = new List<(Cliente Cliente, ContaGrafica Conta)>();
            foreach (var cliente in clientes)
            {
                var conta = await _contas.ObterFilhotePorClienteAsync(cliente.Id, ct);
                if (conta is not null) clientesComContas.Add((cliente, conta));
            }

            foreach (var item in cesta.Itens)
            {
                var preco = cotacoes[item.Ticker].PrecoFechamento;
                var totalDisponivel = qtdDisponivel[item.Ticker];
                var totalDistribuido = 0;

                var distsPorCliente = new List<(Cliente, ContaGrafica, int)>();

                // Calcular quantidade por cliente (truncar)
                foreach (var (cliente, conta) in clientesComContas)
                {
                    var proporcao = aportes[cliente] / totalAportes;
                    var qtdCliente = (int)(totalDisponivel * proporcao); // truncar
                    distsPorCliente.Add((cliente, conta, qtdCliente));
                    totalDistribuido += qtdCliente;
                }

                // Residuo
                var residuoFinal = totalDisponivel - totalDistribuido;

                // Registrar distribuições
                foreach (var (cliente, conta, qtdCliente) in distsPorCliente)
                {
                    if (qtdCliente <= 0) continue;

                    var custodiaFilhote = await _custodias.ObterOuCriarAsync(conta.Id, item.Ticker, ct);
                    custodiaFilhote.RegistrarCompra(qtdCliente, preco);
                    await _custodias.AtualizarAsync(custodiaFilhote, ct);

                    var ordemRef = ordensGeradas.FirstOrDefault(o => o.Ticker.StartsWith(item.Ticker));
                    if (ordemRef is not null)
                    {
                        var dist = Distribuicao.Criar(ordemRef.Id, custodiaFilhote.Id, item.Ticker, qtdCliente, preco);
                        await _distribuicoes.AdicionarAsync(dist, ct);

                        // IR dedo-duro
                        var eventoIR = EventoIR.CriarDedoDuro(cliente.Id, dist.ValorOperacao);
                        await _eventosIR.AdicionarAsync(eventoIR, ct);

                        await _kafka.PublicarIRDedoDuroAsync(new IRDedoDuroMessage(
                            cliente.Id, cliente.CPF, item.Ticker, "COMPRA",
                            qtdCliente, preco, dist.ValorOperacao, eventoIR.ValorIR, DateTime.UtcNow), ct);

                        eventoIR.MarcarPublicado();
                        await _eventosIR.AtualizarAsync(eventoIR, ct);
                        eventosIR++;
                    }
                }

                // Atualizar saldo master com residuo
                var custMaster = await _custodias.ObterOuCriarAsync(contaMaster.Id, item.Ticker, ct);
                // Descontar o que foi distribuído (manter apenas residuo)
                if (custMaster.Quantidade > residuoFinal)
                    custMaster.RegistrarVenda(custMaster.Quantidade - residuoFinal);
                await _custodias.AtualizarAsync(custMaster, ct);
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitAsync(ct);

            // Montar resultado
            var residuosFinais = (await _custodias.ListarMasterAsync(ct))
                .Where(c => c.Quantidade > 0)
                .Select(c => new ResiduoDto(c.Ticker, c.Quantidade))
                .ToList();

            return new ExecutarCompraResult(
                dataReferencia, clientes.Count, totalConsolidado,
                ordensDto, distribuicoesDto, residuosFinais, eventosIR);
        }
        catch
        {
            await _uow.RollbackAsync(ct);
            throw;
        }
    }

    private static void ValidarCotacoes(List<string> tickers, IReadOnlyDictionary<string, Cotacao> cotacoes)
    {
        var faltando = tickers.Where(t => !cotacoes.ContainsKey(t)).ToList();
        if (faltando.Any())
            throw new DomainException(
                $"Cotação não encontrada para: {string.Join(", ", faltando)}",
                "COTACAO_NAO_ENCONTRADA");
    }

    private static ExecutarCompraResult EmptyResult(DateTime data) =>
        new(data, 0, 0, new(), new(), new(), 0);
}