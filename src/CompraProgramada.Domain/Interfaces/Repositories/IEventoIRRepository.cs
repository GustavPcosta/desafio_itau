using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Repositories;

public interface IEventoIRRepository
{
    Task AdicionarAsync(EventoIR evento, CancellationToken ct = default);
    Task AtualizarAsync(EventoIR evento, CancellationToken ct = default);
    Task<decimal> SomarVendasNoMesAsync(long clienteId, int ano, int mes, CancellationToken ct = default);
    Task<IReadOnlyList<EventoIR>> ListarNaoPublicadosAsync(CancellationToken ct = default);
}