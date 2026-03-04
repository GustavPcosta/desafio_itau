using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface IRebalanceamentoRepository
{
    Task AdicionarAsync(Rebalanceamento rebal, CancellationToken ct = default);
    Task AdicionarVariosAsync(IEnumerable<Rebalanceamento> rebals, CancellationToken ct = default);
}