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

public class ContaGraficaRepository : IContaGraficaRepository
{
    private readonly AppDbContext _ctx;

    public ContaGraficaRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<ContaGrafica?> ObterPorIdAsync(long id, CancellationToken ct = default) =>
        _ctx.ContasGraficas
            .Include(c => c.Custodias)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<ContaGrafica?> ObterMasterAsync(CancellationToken ct = default) =>
        _ctx.ContasGraficas
            .FirstOrDefaultAsync(c => c.Tipo == TipoConta.MASTER, ct);

    public Task<ContaGrafica?> ObterFilhotePorClienteAsync(long clienteId, CancellationToken ct = default) =>
        _ctx.ContasGraficas
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.Tipo == TipoConta.FILHOTE, ct);

    public async Task AdicionarAsync(ContaGrafica conta, CancellationToken ct = default) =>
        await _ctx.ContasGraficas.AddAsync(conta, ct);

    public async Task<string> GerarNumeroContaFilhoteAsync(CancellationToken ct = default)
    {
        var total = await _ctx.ContasGraficas
            .CountAsync(c => c.Tipo == TipoConta.FILHOTE, ct);

        // Formato: FLH-000001, FLH-000002, ...
        return $"FLH-{(total + 1):D6}";
    }
}