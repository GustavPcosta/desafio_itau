using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;
//using CompraProgramada.Domain.Interfaces.Repositories;
public interface ICestaRecomendacaoRepository
{
    Task<CestaRecomendacao?> ObterAtivaAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CestaRecomendacao>> ListarHistoricoAsync(CancellationToken ct = default);
    Task<CestaRecomendacao?> ObterPorIdAsync(long id, CancellationToken ct = default);
    Task AdicionarAsync(CestaRecomendacao cesta, CancellationToken ct = default);
    Task AtualizarAsync(CestaRecomendacao cesta, CancellationToken ct = default);
}