using MediatR;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Application.Commands.Clientes;

public record AderirProdutoCommand(string Nome, string CPF, string Email, decimal ValorMensal)
    : IRequest<AderirProdutoResult>;

public record AderirProdutoResult(
    long ClienteId, string Nome, string CPF, string Email,
    decimal ValorMensal, bool Ativo, DateTime DataAdesao,
    ContaGraficaDto ContaGrafica);

public record ContaGraficaDto(long Id, string NumeroConta, string Tipo, DateTime DataCriacao);

// Handler
public class AderirProdutoHandler : IRequestHandler<AderirProdutoCommand, AderirProdutoResult>
{
    private readonly IClienteRepository _clientes;
    private readonly IContaGraficaRepository _contas;
    private readonly ICustodiaRepository _custodias;
    private readonly IUnitOfWork _uow;

    public AderirProdutoHandler(IClienteRepository clientes, IContaGraficaRepository contas,
        ICustodiaRepository custodias, IUnitOfWork uow)
    {
        _clientes = clientes; _contas = contas; _custodias = custodias; _uow = uow;
    }

    public async Task<AderirProdutoResult> Handle(AderirProdutoCommand cmd, CancellationToken ct)
    {
        var cpfLimpo = cmd.CPF.Replace(".", "").Replace("-", "");
        var existente = await _clientes.ObterPorCpfAsync(cpfLimpo, ct);
        if (existente is not null)
            throw new DomainException("CPF já cadastrado no sistema.", "CLIENTE_CPF_DUPLICADO");

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var cliente = Cliente.Criar(cmd.Nome, cpfLimpo, cmd.Email, cmd.ValorMensal);
            await _clientes.AdicionarAsync(cliente, ct);
            await _uow.SaveChangesAsync(ct);

            var numeroConta = await _contas.GerarNumeroContaFilhoteAsync(ct);
            var conta = ContaGrafica.CriarFilhote(cliente.Id, numeroConta);
            await _contas.AdicionarAsync(conta, ct);
            await _uow.SaveChangesAsync(ct);

            await _uow.CommitAsync(ct);

            return new AderirProdutoResult(
                cliente.Id, cliente.Nome, cliente.CPF, cliente.Email,
                cliente.ValorMensal, cliente.Ativo, cliente.DataAdesao,
                new ContaGraficaDto(conta.Id, conta.NumeroConta, conta.Tipo.ToString(), conta.DataCriacao));
        }
        catch
        {
            await _uow.RollbackAsync(ct);
            throw;
        }
    }
}
