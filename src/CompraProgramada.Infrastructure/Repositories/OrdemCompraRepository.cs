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

public class OrdemCompraRepository : IOrdemCompraRepository
{
    private readonly AppDbContext _ctx;

    public OrdemCompraRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<OrdemCompra?> ObterPorIdAsync(long id, CancellationToken ct = default) =>
        _ctx.OrdensCompra.FindAsync(new object[] { id }, ct).AsTask();

    public Task<bool> ExisteCompraParaDataAsync(DateTime data, CancellationToken ct = default) =>
        _ctx.OrdensCompra
            .AnyAsync(o => o.DataExecucao.Date == data.Date, ct);

    public async Task AdicionarAsync(OrdemCompra ordem, CancellationToken ct = default) =>
        await _ctx.OrdensCompra.AddAsync(ordem, ct);

    public async Task AdicionarVariasAsync(IEnumerable<OrdemCompra> ordens, CancellationToken ct = default) =>
        await _ctx.OrdensCompra.AddRangeAsync(ordens, ct);

    public Task<OrdemCompra?> ObterUltimaOrdemPorTickerAsync(long contaMasterId, string ticker, CancellationToken ct = default) =>
        _ctx.OrdensCompra
            .Where(o => o.ContaMasterId == contaMasterId
                     && (o.Ticker == ticker || o.Ticker == ticker + "F"))
            .OrderByDescending(o => o.DataExecucao)
            .FirstOrDefaultAsync(ct);
}