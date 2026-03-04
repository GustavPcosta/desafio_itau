using MediatR;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.Domain.Interfaces.Repositories; 
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Application.Commands.Clientes;

public record SairProdutoCommand(long ClienteId) : IRequest<SairProdutoResult>;
public record SairProdutoResult(long ClienteId, string Nome, bool Ativo, DateTime DataSaida, string Mensagem);

public class SairProdutoHandler : IRequestHandler<SairProdutoCommand, SairProdutoResult>
{
    private readonly IClienteRepository _clientes;
    private readonly IUnitOfWork _uow;

    public SairProdutoHandler(IClienteRepository clientes, IUnitOfWork uow)
    { _clientes = clientes; _uow = uow; }

    public async Task<SairProdutoResult> Handle(SairProdutoCommand cmd, CancellationToken ct)
    {
        var cliente = await _clientes.ObterPorIdAsync(cmd.ClienteId, ct)
            ?? throw new NotFoundException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        if (!cliente.Ativo)
            throw new DomainException("Cliente já havia saído do produto.", "CLIENTE_JA_INATIVO");

        cliente.Desativar();
        await _clientes.AtualizarAsync(cliente, ct);
        await _uow.SaveChangesAsync(ct);

        return new SairProdutoResult(cliente.Id, cliente.Nome, false, DateTime.UtcNow,
            "Adesão encerrada. Sua posição em custódia foi mantida.");
    }
}