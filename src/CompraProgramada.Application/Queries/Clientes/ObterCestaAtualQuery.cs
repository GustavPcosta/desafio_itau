
using MediatR;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Application.Queries.Clientes;

public record ObterCestaAtualQuery : IRequest<CestaAtualDto>;

// ── DTOs ─────────────────────────────────────────────────

public record CestaAtualDto(
    long CestaId,
    string Nome,
    bool Ativa,
    DateTime DataCriacao,
    List<ItemCestaAtualDto> Itens,
    decimal SomaPercentuais);

public record ItemCestaAtualDto(
    string Ticker,
    decimal Percentual,
    decimal? CotacaoAtual,
    DateTime? DataUltimaCotacao);

// ── Handler ──────────────────────────────────────────────

public class ObterCestaAtualHandler : IRequestHandler<ObterCestaAtualQuery, CestaAtualDto>
{
    private readonly ICestaRecomendacaoRepository _cestas;
    private readonly ICotacaoRepository _cotacoes;

    public ObterCestaAtualHandler(
        ICestaRecomendacaoRepository cestas,
        ICotacaoRepository cotacoes)
    {
        _cestas   = cestas;
        _cotacoes = cotacoes;
    }

    public async Task<CestaAtualDto> Handle(ObterCestaAtualQuery _, CancellationToken ct)
    {
        var cesta = await _cestas.ObterAtivaAsync(ct)
            ?? throw new NotFoundException("Nenhuma cesta ativa encontrada.", "CESTA_NAO_ENCONTRADA");

        var tickers  = cesta.Itens.Select(i => i.Ticker).ToList();
        var cotacoes = await _cotacoes.ObterUltimasAsync(tickers, ct);

        var itens = cesta.Itens
            .OrderByDescending(i => i.Percentual)
            .Select(i =>
            {
                cotacoes.TryGetValue(i.Ticker, out var cot);
                return new ItemCestaAtualDto(
                    i.Ticker,
                    i.Percentual,
                    cot?.PrecoFechamento,
                    cot?.DataPregao);
            })
            .ToList();

        return new CestaAtualDto(
            cesta.Id,
            cesta.Nome,
            cesta.Ativa,
            cesta.DataCriacao,
            itens,
            itens.Sum(i => i.Percentual));
    }
}