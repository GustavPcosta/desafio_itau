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

public class CustodiaRepository : ICustodiaRepository
{
    private readonly AppDbContext _ctx;

    public CustodiaRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Custodia?> ObterAsync(long contaGraficaId, string ticker, CancellationToken ct = default) =>
        _ctx.Custodias
            .FirstOrDefaultAsync(c => c.ContaGraficaId == contaGraficaId && c.Ticker == ticker, ct);

    public async Task<IReadOnlyList<Custodia>> ListarPorContaAsync(long contaGraficaId, CancellationToken ct = default) =>
        await _ctx.Custodias
            .Where(c => c.ContaGraficaId == contaGraficaId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Custodia>> ListarMasterAsync(CancellationToken ct = default)
    {
        var master = await _ctx.ContasGraficas
            .FirstOrDefaultAsync(c => c.Tipo == TipoConta.MASTER, ct);

        if (master is null) return new List<Custodia>();

        return await _ctx.Custodias
            .Where(c => c.ContaGraficaId == master.Id)
            .ToListAsync(ct);
    }

    public async Task AdicionarAsync(Custodia custodia, CancellationToken ct = default) =>
        await _ctx.Custodias.AddAsync(custodia, ct);

    public Task AtualizarAsync(Custodia custodia, CancellationToken ct = default)
    {
        _ctx.Custodias.Update(custodia);
        return Task.CompletedTask;
    }

    public async Task<Custodia> ObterOuCriarAsync(long contaGraficaId, string ticker, CancellationToken ct = default)
    {
        var custodia = await ObterAsync(contaGraficaId, ticker, ct);

        if (custodia is not null) return custodia;

        custodia = Custodia.Criar(contaGraficaId, ticker);
        await AdicionarAsync(custodia, ct);
        return custodia;
    }
}