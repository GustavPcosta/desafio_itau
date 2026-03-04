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

public class CotacaoRepository : ICotacaoRepository
{
    private readonly AppDbContext _ctx;
    public CotacaoRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Cotacao?> ObterUltimaAsync(string ticker, CancellationToken ct = default) =>
        _ctx.Cotacoes
            .Where(c => c.Ticker == ticker)
            .OrderByDescending(c => c.DataPregao)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyDictionary<string, Cotacao>> ObterUltimasAsync(
        IEnumerable<string> tickers, CancellationToken ct = default)
    {
        var lista = tickers.ToList();
        return await _ctx.Cotacoes
            .Where(c => lista.Contains(c.Ticker))
            .GroupBy(c => c.Ticker)
            .Select(g => g.OrderByDescending(c => c.DataPregao).First())
            .ToDictionaryAsync(c => c.Ticker, ct);
    }

    public async Task<IReadOnlyList<Cotacao>> ListarPorDataAsync(DateTime data, CancellationToken ct = default) =>
        await _ctx.Cotacoes.Where(c => c.DataPregao.Date == data.Date).ToListAsync(ct);

    public async Task UpsertAsync(IEnumerable<Cotacao> cotacoes, CancellationToken ct = default)
    {
        foreach (var cot in cotacoes)
        {
            var existe = await _ctx.Cotacoes
                .FirstOrDefaultAsync(c => c.DataPregao.Date == cot.DataPregao.Date && c.Ticker == cot.Ticker, ct);
            if (existe is null) await _ctx.Cotacoes.AddAsync(cot, ct);
        }
        await _ctx.SaveChangesAsync(ct);
    }
}

