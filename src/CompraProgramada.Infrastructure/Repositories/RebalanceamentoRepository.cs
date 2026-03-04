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

public class RebalanceamentoRepository : IRebalanceamentoRepository
{
    private readonly AppDbContext _ctx;

    public RebalanceamentoRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task AdicionarAsync(Rebalanceamento rebal, CancellationToken ct = default) =>
        await _ctx.Rebalanceamentos.AddAsync(rebal, ct);

    public async Task AdicionarVariosAsync(IEnumerable<Rebalanceamento> rebals, CancellationToken ct = default) =>
        await _ctx.Rebalanceamentos.AddRangeAsync(rebals, ct);
}