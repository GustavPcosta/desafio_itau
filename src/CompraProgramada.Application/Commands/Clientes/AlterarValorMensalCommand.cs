using MediatR;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Application.Commands.Clientes;

public record AlterarValorMensalCommand(long ClienteId, decimal NovoValorMensal) : IRequest<AlterarValorMensalResult>;
public record AlterarValorMensalResult(long ClienteId, decimal ValorAnterior, decimal ValorNovo, DateTime DataAlteracao, string Mensagem);

public class AlterarValorMensalHandler : IRequestHandler<AlterarValorMensalCommand, AlterarValorMensalResult>
{
    private readonly IClienteRepository _clientes;
    private readonly IUnitOfWork _uow;

    public AlterarValorMensalHandler(IClienteRepository clientes, IUnitOfWork uow)
    { _clientes = clientes; _uow = uow; }

    public async Task<AlterarValorMensalResult> Handle(AlterarValorMensalCommand cmd, CancellationToken ct)
    {
        var cliente = await _clientes.ObterPorIdAsync(cmd.ClienteId, ct)
            ?? throw new NotFoundException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        var anterior = cliente.ValorMensal;
        cliente.AlterarValorMensal(cmd.NovoValorMensal);
        await _clientes.AtualizarAsync(cliente, ct);
        await _uow.SaveChangesAsync(ct);

        return new AlterarValorMensalResult(cliente.Id, anterior, cmd.NovoValorMensal, DateTime.UtcNow,
            "Valor mensal atualizado. O novo valor será considerado a partir da próxima data de compra.");
    }
}
