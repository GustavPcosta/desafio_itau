using CompraProgramada.Domain.Entities;

namespace CompraProgramada.Domain.Interfaces.Services;

public interface IKafkaPublisher
{
    Task PublicarIRDedoDuroAsync(IRDedoDuroMessage message, CancellationToken ct = default);
    Task PublicarIRVendaAsync(IRVendaMessage message, CancellationToken ct = default);
}

public record IRDedoDuroMessage(
    long ClienteId, string CPF, string Ticker,
    string TipoOperacao, int Quantidade,
    decimal PrecoUnitario, decimal ValorOperacao,
    decimal ValorIR, DateTime DataOperacao);

public record IRVendaMessage(
    long ClienteId, string CPF, string MesReferencia,
    decimal TotalVendasMes, decimal LucroLiquido,
    decimal ValorIR, List<DetalheVendaIR> Detalhes, DateTime DataCalculo);

public record DetalheVendaIR(
    string Ticker, int Quantidade,
    decimal PrecoVenda, decimal PrecoMedio, decimal Lucro);