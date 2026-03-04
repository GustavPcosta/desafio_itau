using MediatR;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
using CompraProgramada.Domain.Entities;
namespace CompraProgramada.Application.Queries.Clientes;

public record ObterRentabilidadeQuery(long ClienteId) : IRequest<RentabilidadeDto>;

// ── DTOs ─────────────────────────────────────────────────

public record RentabilidadeDto(
    long ClienteId,
    string Nome,
    DateTime DataConsulta,
    ResumoRentabilidadeDto Rentabilidade,
    List<AporteHistoricoDto> HistoricoAportes,
    List<EvolucaoCarteiraDto> EvolucaoCarteira);

public record ResumoRentabilidadeDto(
    decimal ValorTotalInvestido,
    decimal ValorAtualCarteira,
    decimal PLTotal,
    decimal RentabilidadePercentual);

public record AporteHistoricoDto(
    DateTime Data,
    decimal Valor,
    string Parcela);

public record EvolucaoCarteiraDto(
    DateTime Data,
    decimal ValorCarteira,
    decimal ValorInvestido,
    decimal Rentabilidade);

// ── Handler ──────────────────────────────────────────────

public class ObterRentabilidadeHandler : IRequestHandler<ObterRentabilidadeQuery, RentabilidadeDto>
{
    private readonly IClienteRepository _clientes;
    private readonly IContaGraficaRepository _contas;
    private readonly ICustodiaRepository _custodias;
    private readonly IDistribuicaoRepository _distribuicoes;
    private readonly ICotacaoRepository _cotacoes;

    public ObterRentabilidadeHandler(
        IClienteRepository clientes,
        IContaGraficaRepository contas,
        ICustodiaRepository custodias,
        IDistribuicaoRepository distribuicoes,
        ICotacaoRepository cotacoes)
    {
        _clientes     = clientes;
        _contas       = contas;
        _custodias    = custodias;
        _distribuicoes = distribuicoes;
        _cotacoes     = cotacoes;
    }

    public async Task<RentabilidadeDto> Handle(ObterRentabilidadeQuery q, CancellationToken ct)
    {
        // ── 1. Carregar entidades base ────────────────────
        var cliente = await _clientes.ObterPorIdAsync(q.ClienteId, ct)
            ?? throw new NotFoundException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        var conta = await _contas.ObterFilhotePorClienteAsync(q.ClienteId, ct)
            ?? throw new NotFoundException("Conta gráfica não encontrada.");

        var custodias = await _custodias.ListarPorContaAsync(conta.Id, ct);

        // ── 2. Cotações atuais ────────────────────────────
        var tickers  = custodias.Select(c => c.Ticker).ToList();
        var cotacoes = await _cotacoes.ObterUltimasAsync(tickers, ct);

        // ── 3. Valores resumo ─────────────────────────────
        var valorAtual     = custodias.Sum(c => c.Quantidade * CotacaoOuMedio(c, cotacoes));
        var valorInvestido = custodias.Sum(c => c.Quantidade * c.PrecoMedio);
        var plTotal        = valorAtual - valorInvestido;
        var rentPct        = valorInvestido > 0 ? plTotal / valorInvestido * 100m : 0m;

        // ── 4. Histórico de aportes ───────────────────────
        // Cada distribuição recebida pelo cliente representa um aporte parcial.
        // Agrupamos por data de distribuição para montar o histórico legível.
        var distribuicoes = await _distribuicoes.ListarPorClienteAsync(q.ClienteId, ct);

        var aportesPorData = distribuicoes
            .GroupBy(d => d.DataDistribuicao.Date)
            .OrderBy(g => g.Key)
            .ToList();

        // Determina quantas datas de aporte existem por mês para calcular a parcela (1/3, 2/3, 3/3)
        var historicoAportes = BuildHistoricoAportes(aportesPorData, cliente.ValorMensal);

        // ── 5. Evolução da carteira ───────────────────────
        // Para cada data de aporte, recalculamos o valor da carteira naquele instante
        // usando o preço médio acumulado até ali (proxy do valor investido) e a
        // cotação vigente. Como não armazenamos snapshot de cotação histórica,
        // usamos o valor investido acumulado como base e aplicamos a rentabilidade
        // proporcional acumulada até a cotação atual — abordagem pragmática para
        // o escopo do desafio técnico.
        var evolucao = BuildEvolucaoCarteira(historicoAportes, valorAtual, valorInvestido);

        return new RentabilidadeDto(
            cliente.Id,
            cliente.Nome,
            DateTime.UtcNow,
            new ResumoRentabilidadeDto(valorInvestido, valorAtual, plTotal, rentPct),
            historicoAportes,
            evolucao);
    }

    // ── Helpers ──────────────────────────────────────────

    /// <summary>
    /// Retorna a cotação de fechamento mais recente do ticker ou, se não
    /// disponível, cai de volta no preço médio de aquisição (evita divisão
    /// por zero e continua funcional mesmo sem COTAHIST carregado).
    /// </summary>
    private static decimal CotacaoOuMedio(Custodia c, IReadOnlyDictionary<string, Cotacao> cotacoes) =>
        cotacoes.TryGetValue(c.Ticker, out var cot) ? cot.PrecoFechamento : c.PrecoMedio;

    /// <summary>
    /// Constrói o histórico de aportes identificando a parcela (1/3, 2/3, 3/3)
    /// pela posição do aporte dentro do mês calendário.
    /// </summary>
    private static List<AporteHistoricoDto> BuildHistoricoAportes(
        List<IGrouping<DateTime, Distribuicao>> aportesPorData,
        decimal valorMensal)
    {
        var resultado = new List<AporteHistoricoDto>();
        var parcelasPorMes = new Dictionary<string, int>(); // "yyyy-MM" → contador

        foreach (var grupo in aportesPorData)
        {
            var chave = grupo.Key.ToString("yyyy-MM");
            parcelasPorMes.TryGetValue(chave, out var parcela);
            parcela++;
            parcelasPorMes[chave] = parcela;

            // O valor da parcela é a soma dos valores distribuídos naquela data
            var valorParcela = grupo.Sum(d => d.Quantidade * d.PrecoUnitario);

            resultado.Add(new AporteHistoricoDto(
                grupo.Key,
                Math.Round(valorParcela, 2),
                $"{parcela}/3"));
        }

        return resultado;
    }

    /// <summary>
    /// Reconstrói a curva de evolução da carteira interpolando linearmente
    /// entre o primeiro aporte e a posição atual.
    ///
    /// Para cada ponto i:
    ///   valorInvestidoAcumulado = soma dos aportes até i
    ///   valorCarteira           = valorInvestidoAcumulado * (1 + rentabilidadeAtual%)
    ///     — assume que a rentabilidade acumulou de forma uniforme ao longo do tempo.
    ///
    /// Limitação aceita: sem cotações históricas por data, esta é a melhor
    /// aproximação possível sem armazenar snapshots diários.
    /// </summary>
    private static List<EvolucaoCarteiraDto> BuildEvolucaoCarteira(
        List<AporteHistoricoDto> aportes,
        decimal valorAtualTotal,
        decimal valorInvestidoTotal)
    {
        if (!aportes.Any()) return new();

        var fatorRentabilidade = valorInvestidoTotal > 0
            ? valorAtualTotal / valorInvestidoTotal
            : 1m;

        var acumulado = 0m;
        var resultado = new List<EvolucaoCarteiraDto>();

        foreach (var aporte in aportes)
        {
            acumulado += aporte.Valor;

            var valorCarteiraPonto = Math.Round(acumulado * fatorRentabilidade, 2);
            var rentPctPonto       = acumulado > 0
                ? Math.Round((valorCarteiraPonto - acumulado) / acumulado * 100m, 2)
                : 0m;

            resultado.Add(new EvolucaoCarteiraDto(
                aporte.Data,
                valorCarteiraPonto,
                Math.Round(acumulado, 2),
                rentPctPonto));
        }

        return resultado;
    }
}