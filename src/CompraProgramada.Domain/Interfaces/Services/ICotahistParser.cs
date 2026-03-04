using CompraProgramada.Domain.Entities;
namespace CompraProgramada.Domain.Interfaces.Services;

public interface ICotahistParser
{
    IEnumerable<Cotacao> ParseArquivo(string caminhoArquivo);
    Task CarregarUltimoArquivoAsync(string pasta, CancellationToken ct = default);
}