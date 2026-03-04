using MediatR;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Interfaces;
namespace CompraProgramada.Application.Commands.Motor;

public record ExecutarCompraCommand(DateTime DataReferencia) : IRequest<ExecutarCompraResult>;
public record ExecutarCompraResult(DateTime DataExecucao, int TotalClientes, decimal TotalConsolidado,
    List<OrdemCompraDto> OrdensCompra, List<DistribuicaoClienteDto> Distribuicoes,
    List<ResiduoDto> ResiduosCustMaster, int EventosIRPublicados);

public record OrdemCompraDto(string Ticker, int QuantidadeTotal, decimal PrecoUnitario, decimal ValorTotal, List<DetalheOrdemDto> Detalhes);
public record DetalheOrdemDto(string Tipo, string Ticker, int Quantidade);
public record DistribuicaoClienteDto(long ClienteId, string Nome, decimal ValorAporte, List<AtivoDistribuidoDto> Ativos);
public record AtivoDistribuidoDto(string Ticker, int Quantidade);
public record ResiduoDto(string Ticker, int Quantidade);