
using CompraProgramada.Domain.Entities;
namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface IClienteRepository
{
    Task<Cliente?> ObterPorIdAsync(long id, CancellationToken ct = default);
    Task<Cliente?> ObterPorCpfAsync(string cpf, CancellationToken ct = default);
    Task<IReadOnlyList<Cliente>> ListarAtivosAsync(CancellationToken ct = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken ct = default);
    Task AtualizarAsync(Cliente cliente, CancellationToken ct = default);
}