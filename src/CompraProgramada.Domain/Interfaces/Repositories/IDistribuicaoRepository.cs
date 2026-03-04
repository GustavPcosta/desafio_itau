using CompraProgramada.Domain.Entities;
namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface IDistribuicaoRepository
{
    Task AdicionarAsync(Distribuicao dist, CancellationToken ct = default);
    Task AdicionarVariasAsync(IEnumerable<Distribuicao> dists, CancellationToken ct = default);
    Task<IReadOnlyList<Distribuicao>> ListarPorClienteAsync(long clienteId, CancellationToken ct = default);
}