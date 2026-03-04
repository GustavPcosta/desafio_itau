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

public class CestaRecomendacaoRepository : ICestaRecomendacaoRepository
{
    private readonly AppDbContext _ctx;

    public CestaRecomendacaoRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<CestaRecomendacao?> ObterAtivaAsync(CancellationToken ct = default) =>
        _ctx.Cestas
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.Ativa, ct);

    public async Task<IReadOnlyList<CestaRecomendacao>> ListarHistoricoAsync(CancellationToken ct = default) =>
        await _ctx.Cestas
            .Include(c => c.Itens)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(ct);

    public Task<CestaRecomendacao?> ObterPorIdAsync(long id, CancellationToken ct = default) =>
        _ctx.Cestas
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AdicionarAsync(CestaRecomendacao cesta, CancellationToken ct = default) =>
        await _ctx.Cestas.AddAsync(cesta, ct);

    public Task AtualizarAsync(CestaRecomendacao cesta, CancellationToken ct = default)
    {
        _ctx.Cestas.Update(cesta);
        return Task.CompletedTask;
    }
}
