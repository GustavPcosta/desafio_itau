using CompraProgramada.Domain.Entities;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace CompraProgramada.Infrastructure.Repositories;

public class EventoIRRepository : IEventoIRRepository
{
    private readonly AppDbContext _ctx;

    public EventoIRRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task AdicionarAsync(EventoIR evento, CancellationToken ct = default) =>
        await _ctx.EventosIR.AddAsync(evento, ct);

    public Task AtualizarAsync(EventoIR evento, CancellationToken ct = default)
    {
        _ctx.EventosIR.Update(evento);
        return Task.CompletedTask;
    }

    public Task<decimal> SomarVendasNoMesAsync(long clienteId, int ano, int mes, CancellationToken ct = default) =>
        _ctx.EventosIR
            .Where(e => e.ClienteId == clienteId
                     && e.Tipo == TipoEventoIR.IR_VENDA
                     && e.DataEvento.Year == ano
                     && e.DataEvento.Month == mes)
            .SumAsync(e => (decimal?)e.ValorBase, ct)
            .ContinueWith(t => t.Result ?? 0m, ct);

    public async Task<IReadOnlyList<EventoIR>> ListarNaoPublicadosAsync(CancellationToken ct = default) =>
        await _ctx.EventosIR
            .Where(e => !e.PublicadoKafka)
            .OrderBy(e => e.DataEvento)
            .ToListAsync(ct);
}
