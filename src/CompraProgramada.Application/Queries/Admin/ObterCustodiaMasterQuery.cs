using MediatR;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
using CompraProgramada.Domain.Entities;
namespace CompraProgramada.Application.Queries.Admin;

public record ObterCustodiaMasterQuery : IRequest<CustodiaMasterDto>;

// ── DTOs ─────────────────────────────────────────────────

public record CustodiaMasterDto(
    ContaMasterInfoDto ContaMaster,
    List<ItemCustodiaMasterDto> Custodia,
    decimal ValorTotalResiduo);

public record ContaMasterInfoDto(
    long Id,
    string NumeroConta,
    string Tipo);

public record ItemCustodiaMasterDto(
    string Ticker,
    int Quantidade,
    decimal PrecoMedio,
    decimal ValorAtual,
    string Origem);

// ── Handler ──────────────────────────────────────────────

public class ObterCustodiaMasterHandler : IRequestHandler<ObterCustodiaMasterQuery, CustodiaMasterDto>
{
    private readonly IContaGraficaRepository _contas;
    private readonly ICustodiaRepository _custodias;
    private readonly ICotacaoRepository _cotacoes;
    private readonly IOrdemCompraRepository _ordens;

    public ObterCustodiaMasterHandler(
        IContaGraficaRepository contas,
        ICustodiaRepository custodias,
        ICotacaoRepository cotacoes,
        IOrdemCompraRepository ordens)
    {
        _contas    = contas;
        _custodias = custodias;
        _cotacoes  = cotacoes;
        _ordens    = ordens;
    }

    public async Task<CustodiaMasterDto> Handle(ObterCustodiaMasterQuery _, CancellationToken ct)
    {
        // ── 1. Localizar conta master ─────────────────────
        var contaMaster = await _contas.ObterMasterAsync(ct)
            ?? throw new NotFoundException("Conta master não encontrada.");

        // ── 2. Listar custódias com saldo > 0 ─────────────
        var custodias = (await _custodias.ListarMasterAsync(ct))
            .Where(c => c.Quantidade > 0)
            .ToList();

        if (!custodias.Any())
            return new CustodiaMasterDto(
                new ContaMasterInfoDto(contaMaster.Id, contaMaster.NumeroConta, contaMaster.Tipo.ToString()),
                new List<ItemCustodiaMasterDto>(),
                0m);

        // ── 3. Cotações atuais para valorização ───────────
        var tickers  = custodias.Select(c => c.Ticker).ToList();
        var cotacoes = await _cotacoes.ObterUltimasAsync(tickers, ct);

        // ── 4. Montar itens com origem (última ordem de compra do ticker) ──
        var itens = new List<ItemCustodiaMasterDto>();

        foreach (var c in custodias)
        {
            var cotacao   = cotacoes.TryGetValue(c.Ticker, out var co) ? co.PrecoFechamento : c.PrecoMedio;
            var valorAtual = Math.Round(c.Quantidade * cotacao, 2);

            var ultimaOrdem = await _ordens.ObterUltimaOrdemPorTickerAsync(contaMaster.Id, c.Ticker, ct);
            var origem = ultimaOrdem is not null
                ? $"Resíduo distribuição {ultimaOrdem.DataExecucao:dd/MM/yyyy}"
                : "Resíduo anterior";

            itens.Add(new ItemCustodiaMasterDto(
                c.Ticker,
                c.Quantidade,
                Math.Round(c.PrecoMedio, 4),
                valorAtual,
                origem));
        }

        var totalResiduo = itens.Sum(i => i.ValorAtual);

        return new CustodiaMasterDto(
            new ContaMasterInfoDto(contaMaster.Id, contaMaster.NumeroConta, contaMaster.Tipo.ToString()),
            itens,
            Math.Round(totalResiduo, 2));
    }
}