
using MediatR;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Application.Queries.Clientes;

public record ObterCarteiraQuery(long ClienteId) : IRequest<CarteiraDto>;

public record CarteiraDto(
    long ClienteId, string Nome, string ContaGrafica,
    DateTime DataConsulta, ResumoCarteiraDto Resumo,
    List<AtivoCarteiraDto> Ativos);

public record ResumoCarteiraDto(decimal ValorTotalInvestido, decimal ValorAtualCarteira, decimal PLTotal, decimal RentabilidadePercentual);

public record AtivoCarteiraDto(
    string Ticker, int Quantidade, decimal PrecoMedio,
    decimal CotacaoAtual, decimal ValorAtual,
    decimal PL, decimal PLPercentual, decimal ComposicaoCarteira);

public class ObterCarteiraHandler : IRequestHandler<ObterCarteiraQuery, CarteiraDto>
{
    private readonly IClienteRepository _clientes;
    private readonly IContaGraficaRepository _contas;
    private readonly ICustodiaRepository _custodias;
    private readonly ICotacaoRepository _cotacoes;

    public ObterCarteiraHandler(IClienteRepository clientes, IContaGraficaRepository contas,
        ICustodiaRepository custodias, ICotacaoRepository cotacoes)
    { _clientes = clientes; _contas = contas; _custodias = custodias; _cotacoes = cotacoes; }

    public async Task<CarteiraDto> Handle(ObterCarteiraQuery q, CancellationToken ct)
    {
        var cliente = await _clientes.ObterPorIdAsync(q.ClienteId, ct)
            ?? throw new NotFoundException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        var conta = await _contas.ObterFilhotePorClienteAsync(q.ClienteId, ct)
            ?? throw new NotFoundException("Conta gráfica não encontrada.");

        var custodias = await _custodias.ListarPorContaAsync(conta.Id, ct);
        var tickers = custodias.Select(c => c.Ticker).ToList();
        var cotacoes = await _cotacoes.ObterUltimasAsync(tickers, ct);

        var ativos = custodias.Select(c =>
        {
            var cot = cotacoes.TryGetValue(c.Ticker, out var co) ? co.PrecoFechamento : c.PrecoMedio;
            var valorAtual = c.Quantidade * cot;
            var pl = (cot - c.PrecoMedio) * c.Quantidade;
            var plPct = c.PrecoMedio > 0 ? (cot - c.PrecoMedio) / c.PrecoMedio * 100 : 0;
            return new { c, cot, valorAtual, pl, plPct };
        }).ToList();

        var totalAtual = ativos.Sum(a => a.valorAtual);
        var totalInvestido = custodias.Sum(c => c.Quantidade * c.PrecoMedio);
        var plTotal = totalAtual - totalInvestido;
        var rent = totalInvestido > 0 ? plTotal / totalInvestido * 100 : 0;

        return new CarteiraDto(
            cliente.Id, cliente.Nome, conta.NumeroConta, DateTime.UtcNow,
            new ResumoCarteiraDto(totalInvestido, totalAtual, plTotal, rent),
            ativos.Select(a => new AtivoCarteiraDto(
                a.c.Ticker, a.c.Quantidade, a.c.PrecoMedio, a.cot,
                a.valorAtual, a.pl, a.plPct,
                totalAtual > 0 ? a.valorAtual / totalAtual * 100 : 0)).ToList());
    }
}