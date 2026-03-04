using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface IOrdemCompraRepository
{
    Task<OrdemCompra?> ObterPorIdAsync(long id, CancellationToken ct = default);
    Task<bool> ExisteCompraParaDataAsync(DateTime data, CancellationToken ct = default);
    Task AdicionarAsync(OrdemCompra ordem, CancellationToken ct = default);
    Task AdicionarVariasAsync(IEnumerable<OrdemCompra> ordens, CancellationToken ct = default);

    Task<OrdemCompra?> ObterUltimaOrdemPorTickerAsync(
        long contaId,
        string ticker,
        CancellationToken ct = default);
}