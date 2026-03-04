using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CompraProgramada.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _ctx;
    public ClienteRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Cliente?> ObterPorIdAsync(long id, CancellationToken ct = default) =>
        _ctx.Clientes.FindAsync(new object[] { id }, ct).AsTask();

    public Task<Cliente?> ObterPorCpfAsync(string cpf, CancellationToken ct = default) =>
        _ctx.Clientes.FirstOrDefaultAsync(c => c.CPF == cpf, ct);

    public async Task<IReadOnlyList<Cliente>> ListarAtivosAsync(CancellationToken ct = default) =>
        await _ctx.Clientes.Where(c => c.Ativo).ToListAsync(ct);

    public async Task AdicionarAsync(Cliente cliente, CancellationToken ct = default) =>
        await _ctx.Clientes.AddAsync(cliente, ct);

    public Task AtualizarAsync(Cliente cliente, CancellationToken ct = default)
    {
        _ctx.Clientes.Update(cliente);
        return Task.CompletedTask;
    }
}