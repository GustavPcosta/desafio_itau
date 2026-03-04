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

public class DistribuicaoRepository : IDistribuicaoRepository
{
    private readonly AppDbContext _ctx;

    public DistribuicaoRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task AdicionarAsync(Distribuicao dist, CancellationToken ct = default) =>
        await _ctx.Distribuicoes.AddAsync(dist, ct);

    public async Task AdicionarVariasAsync(IEnumerable<Distribuicao> dists, CancellationToken ct = default) =>
        await _ctx.Distribuicoes.AddRangeAsync(dists, ct);

    public async Task<IReadOnlyList<Distribuicao>> ListarPorClienteAsync(long clienteId, CancellationToken ct = default)
    {
        // Distribuições são vinculadas à custódia filhote do cliente.
        // Fazemos o join via ContaGrafica para filtrar pelo clienteId.
        return await _ctx.Distribuicoes
            .Join(
                _ctx.Custodias,
                d => d.CustodiaFilhoteId,
                c => c.Id,
                (d, c) => new { Distribuicao = d, Custodia = c })
            .Join(
                _ctx.ContasGraficas,
                dc => dc.Custodia.ContaGraficaId,
                cg => cg.Id,
                (dc, cg) => new { dc.Distribuicao, ContaGrafica = cg })
            .Where(x => x.ContaGrafica.ClienteId == clienteId)
            .OrderBy(x => x.Distribuicao.DataDistribuicao)
            .Select(x => x.Distribuicao)
            .ToListAsync(ct);
    }
}