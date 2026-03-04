using MediatR;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Application.Queries.Admin;

public record ListarHistoricoCestasQuery : IRequest<HistoricoCestasDto>;

// ── DTOs ─────────────────────────────────────────────────

public record HistoricoCestasDto(List<CestaHistoricoDto> Cestas);

public record CestaHistoricoDto(
    long CestaId,
    string Nome,
    bool Ativa,
    DateTime DataCriacao,
    DateTime? DataDesativacao,
    List<ItemCestaHistoricoDto> Itens);

public record ItemCestaHistoricoDto(
    string Ticker,
    decimal Percentual);

public record ErroDto(string Mensagem);

// ── Handler ──────────────────────────────────────────────

public class ListarHistoricoCestasHandler : IRequestHandler<ListarHistoricoCestasQuery, HistoricoCestasDto>
{
    private readonly ICestaRecomendacaoRepository _cestas;

    public ListarHistoricoCestasHandler(ICestaRecomendacaoRepository cestas)
        => _cestas = cestas;

    public async Task<HistoricoCestasDto> Handle(ListarHistoricoCestasQuery _, CancellationToken ct)
    {
        var cestas = await _cestas.ListarHistoricoAsync(ct);

        var dtos = cestas
            .OrderByDescending(c => c.DataCriacao)
            .Select(c => new CestaHistoricoDto(
                c.Id,
                c.Nome,
                c.Ativa,
                c.DataCriacao,
                c.DataDesativacao,
                c.Itens
                    .OrderByDescending(i => i.Percentual)
                    .Select(i => new ItemCestaHistoricoDto(i.Ticker, i.Percentual))
                    .ToList()))
            .ToList();

        return new HistoricoCestasDto(dtos);
    }
}