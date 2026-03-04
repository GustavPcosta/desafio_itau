using CompraProgramada.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace CompraProgramada.Infrastructure.Parsers;

public class CotahistParser : ICotahistParser
{
    private readonly ICotacaoRepository _repo;
    private readonly ILogger<CotahistParser> _logger;

    public CotahistParser(ICotacaoRepository repo, ILogger<CotahistParser> logger)
    { _repo = repo; _logger = logger; }

    public IEnumerable<Cotacao> ParseArquivo(string caminho)
    {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        var encoding = System.Text.Encoding.GetEncoding("ISO-8859-1");

        foreach (var linha in File.ReadLines(caminho, encoding))
        {
            if (linha.Length < 245) continue;
            if (linha[..2] != "01") continue;

            var tipoMercado = int.Parse(linha.Substring(24, 3).Trim());
            if (tipoMercado != 10 && tipoMercado != 20) continue;

            var codbdi = linha.Substring(10, 2).Trim();
            if (codbdi != "02" && codbdi != "96") continue;

            DateTime dataPregao;
            try { dataPregao = DateTime.ParseExact(linha.Substring(2, 8), "yyyyMMdd", null); }
            catch { continue; }

            yield return Cotacao.Criar(
                dataPregao,
                ticker:     linha.Substring(12, 12).Trim(),
                abertura:   ParsePreco(linha.Substring(56, 13)),
                fechamento: ParsePreco(linha.Substring(108, 13)),
                maximo:     ParsePreco(linha.Substring(69, 13)),
                minimo:     ParsePreco(linha.Substring(82, 13)));
        }
    }

    public async Task CarregarUltimoArquivoAsync(string pasta, CancellationToken ct = default)
    {
        var arquivos = Directory.GetFiles(pasta, "COTAHIST_D*.TXT")
            .OrderByDescending(f => f).ToList();

        if (!arquivos.Any())
        {
            _logger.LogWarning("Nenhum arquivo COTAHIST encontrado em {Pasta}", pasta);
            return;
        }

        var ultimo = arquivos.First();
        _logger.LogInformation("Carregando COTAHIST: {Arquivo}", ultimo);
        var cotacoes = ParseArquivo(ultimo).ToList();
        await _repo.UpsertAsync(cotacoes, ct);
        _logger.LogInformation("COTAHIST carregado: {Count} cotações", cotacoes.Count);
    }

    private static decimal ParsePreco(string raw) =>
        long.TryParse(raw.Trim(), out var v) ? v / 100m : 0m;
}