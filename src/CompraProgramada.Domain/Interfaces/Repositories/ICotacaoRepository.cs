using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface ICotacaoRepository
{
    Task<Cotacao?> ObterUltimaAsync(string ticker, CancellationToken ct = default);
    Task<IReadOnlyDictionary<string, Cotacao>> ObterUltimasAsync(IEnumerable<string> tickers, CancellationToken ct = default);
    Task<IReadOnlyList<Cotacao>> ListarPorDataAsync(DateTime data, CancellationToken ct = default);
    Task UpsertAsync(IEnumerable<Cotacao> cotacoes, CancellationToken ct = default);
}