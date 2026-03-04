using CompraProgramada.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CompraProgramada.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;
    private IDbContextTransaction? _tx;

    public UnitOfWork(AppDbContext ctx) => _ctx = ctx;

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        _tx = await _ctx.Database.BeginTransactionAsync(ct);
    public async Task CommitAsync(CancellationToken ct = default) { await _tx!.CommitAsync(ct); _tx = null; }
    public async Task RollbackAsync(CancellationToken ct = default) { await _tx!.RollbackAsync(ct); _tx = null; }
    public void Dispose() => _tx?.Dispose();
}

