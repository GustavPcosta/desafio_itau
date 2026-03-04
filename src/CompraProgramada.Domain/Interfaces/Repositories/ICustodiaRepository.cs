using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface ICustodiaRepository
{
    Task<Custodia?> ObterAsync(long contaGraficaId, string ticker, CancellationToken ct = default);
    Task<IReadOnlyList<Custodia>> ListarPorContaAsync(long contaGraficaId, CancellationToken ct = default);
    Task<IReadOnlyList<Custodia>> ListarMasterAsync(CancellationToken ct = default);
    Task AdicionarAsync(Custodia custodia, CancellationToken ct = default);
    Task AtualizarAsync(Custodia custodia, CancellationToken ct = default);
    Task<Custodia> ObterOuCriarAsync(long contaGraficaId, string ticker, CancellationToken ct = default);
}
