using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface IContaGraficaRepository
{
    Task<ContaGrafica?> ObterPorIdAsync(long id, CancellationToken ct = default);
    Task<ContaGrafica?> ObterMasterAsync(CancellationToken ct = default);
    Task<ContaGrafica?> ObterFilhotePorClienteAsync(long clienteId, CancellationToken ct = default);
    Task AdicionarAsync(ContaGrafica conta, CancellationToken ct = default);
    Task<string> GerarNumeroContaFilhoteAsync(CancellationToken ct = default);
}