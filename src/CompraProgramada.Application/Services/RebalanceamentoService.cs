using MediatR;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Domain.Interfaces.Services;
using CompraProgramada.Domain.Exceptions;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Interfaces;
namespace CompraProgramada.Application.Services;

public class RebalanceamentoService
{
    private readonly IClienteRepository _clientes;
    private readonly IContaGraficaRepository _contas;
    private readonly ICustodiaRepository _custodias;
    private readonly ICestaRecomendacaoRepository _cestas;
    private readonly IRebalanceamentoRepository _rebalanceamentos;
    private readonly IEventoIRRepository _eventosIR;
    private readonly ICotacaoRepository _cotacoes;
    private readonly IKafkaPublisher _kafka;
    private readonly IUnitOfWork _uow;

    private const decimal LimiarDesvio = 5m; // 5 pontos percentuais

    public RebalanceamentoService(
        IClienteRepository clientes, IContaGraficaRepository contas,
        ICustodiaRepository custodias, ICestaRecomendacaoRepository cestas,
        IRebalanceamentoRepository rebalanceamentos, IEventoIRRepository eventosIR,
        ICotacaoRepository cotacoes, IKafkaPublisher kafka, IUnitOfWork uow)
    {
        _clientes = clientes; _contas = contas; _custodias = custodias;
        _cestas = cestas; _rebalanceamentos = rebalanceamentos; _eventosIR = eventosIR;
        _cotacoes = cotacoes; _kafka = kafka; _uow = uow;
    }

    public async Task RebalancearPorMudancaCestaAsync(long novaCestaId, CancellationToken ct = default)
    {
        var novaCesta = await _cestas.ObterPorIdAsync(novaCestaId, ct)
            ?? throw new NotFoundException("Cesta não encontrada.");

        var clientes = await _clientes.ListarAtivosAsync(ct);
        var tickers = novaCesta.Itens.Select(i => i.Ticker)
            .Concat(clientes.SelectMany(_ => new[] { "BBDC4", "WEGE3" })) // todos os possíveis
            .Distinct().ToList();
        var cotacoes = await _cotacoes.ObterUltimasAsync(tickers, ct);

        foreach (var cliente in clientes)
            await RebalancearClienteAsync(cliente, novaCesta, cotacoes, TipoRebalanceamento.MUDANCA_CESTA, ct);
    }

    public async Task RebalancearPorDesvioAsync(long clienteId, CancellationToken ct = default)
    {
        var cliente = await _clientes.ObterPorIdAsync(clienteId, ct)
            ?? throw new NotFoundException("Cliente não encontrado.");

        var cesta = await _cestas.ObterAtivaAsync(ct)
            ?? throw new DomainException("Nenhuma cesta ativa.", "CESTA_NAO_ENCONTRADA");

        var cotacoes = await _cotacoes.ObterUltimasAsync(cesta.Itens.Select(i => i.Ticker), ct);
        await RebalancearClienteAsync(cliente, cesta, cotacoes, TipoRebalanceamento.DESVIO, ct);
    }

    private async Task RebalancearClienteAsync(
        Cliente cliente, CestaRecomendacao cesta,
        IReadOnlyDictionary<string, Cotacao> cotacoes,
        TipoRebalanceamento tipo, CancellationToken ct)
    {
        var conta = await _contas.ObterFilhotePorClienteAsync(cliente.Id, ct);
        if (conta is null) return;

        var custodias = (await _custodias.ListarPorContaAsync(conta.Id, ct))
            .ToDictionary(c => c.Ticker);

        var totalVendasMes = await _eventosIR.SomarVendasNoMesAsync(
            cliente.Id, DateTime.Now.Year, DateTime.Now.Month, ct);

        decimal lucroTotalVendas = 0;
        decimal valorTotalVendas = 0;

        await _uow.BeginTransactionAsync(ct);
        try
        {
            // Identificar ativos que saíram da cesta e vender
            var tickersCesta = cesta.Itens.Select(i => i.Ticker).ToHashSet();
            var tickersParaVender = custodias.Keys.Where(t => !tickersCesta.Contains(t)).ToList();

            foreach (var ticker in tickersParaVender)
            {
                var cust = custodias[ticker];
                if (cust.Quantidade == 0) continue;

                var precoVenda = cotacoes.TryGetValue(ticker, out var co) ? co.PrecoFechamento : cust.PrecoMedio;
                var lucro = cust.LucroVenda(cust.Quantidade, precoVenda);
                valorTotalVendas += cust.Quantidade * precoVenda;
                lucroTotalVendas += lucro;

                var rebal = Rebalanceamento.Criar(cliente.Id, tipo, ticker, "", cust.Quantidade * precoVenda);
                await _rebalanceamentos.AdicionarAsync(rebal, ct);
                cust.RegistrarVenda(cust.Quantidade);
                await _custodias.AtualizarAsync(cust, ct);
            }

            // Verificar IR sobre vendas
            var totalVendasAcumulado = totalVendasMes + valorTotalVendas;
            if (totalVendasAcumulado > 20_000m && lucroTotalVendas > 0)
            {
                var ir = EventoIR.CriarIRVenda(cliente.Id, lucroTotalVendas);
                await _eventosIR.AdicionarAsync(ir, ct);
                await _kafka.PublicarIRVendaAsync(new IRVendaMessage(
                    cliente.Id, cliente.CPF,
                    $"{DateTime.Now.Year}-{DateTime.Now.Month:00}",
                    totalVendasAcumulado, lucroTotalVendas, ir.ValorIR,
                    new(), DateTime.UtcNow), ct);
                ir.MarcarPublicado();
                await _eventosIR.AtualizarAsync(ir, ct);
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitAsync(ct);
        }
        catch
        {
            await _uow.RollbackAsync(ct);
            throw;
        }
    }
}