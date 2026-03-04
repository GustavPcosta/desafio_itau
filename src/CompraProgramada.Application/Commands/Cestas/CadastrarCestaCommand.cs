using MediatR;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Application.Notifications;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.Domain.Interfaces.Repositories;
namespace CompraProgramada.Application.Commands.Cestas;

public record ItemCestaInput(string Ticker, decimal Percentual);
public record CadastrarCestaCommand(string Nome, List<ItemCestaInput> Itens) : IRequest<CadastrarCestaResult>;
public record CadastrarCestaResult(long CestaId, bool RebalanceamentoDisparado, List<string> AtivosRemovidos, List<string> AtivosAdicionados);

public class CadastrarCestaHandler : IRequestHandler<CadastrarCestaCommand, CadastrarCestaResult>
{
    private readonly ICestaRecomendacaoRepository _cestas;
    private readonly IUnitOfWork _uow;
    private readonly IMediator _mediator;

    public CadastrarCestaHandler(ICestaRecomendacaoRepository cestas, IUnitOfWork uow, IMediator mediator)
    { _cestas = cestas; _uow = uow; _mediator = mediator; }

    public async Task<CadastrarCestaResult> Handle(CadastrarCestaCommand cmd, CancellationToken ct)
    {
        var cestaAtual = await _cestas.ObterAtivaAsync(ct);

        var novaCesta = CestaRecomendacao.Criar(
            cmd.Nome,
            cmd.Itens.Select(i => (i.Ticker, i.Percentual)));

        List<string> removidos = new(), adicionados = new();
        bool rebalancear = false;

        await _uow.BeginTransactionAsync(ct);
        try
        {
            if (cestaAtual is not null)
            {
                removidos = cestaAtual.TickersQueSairam(novaCesta).ToList();
                adicionados = cestaAtual.TickersQueEntraram(novaCesta).ToList();
                rebalancear = true;
                cestaAtual.Desativar();
                await _cestas.AtualizarAsync(cestaAtual, ct);
            }

            await _cestas.AdicionarAsync(novaCesta, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitAsync(ct);
        }
        catch
        {
            await _uow.RollbackAsync(ct);
            throw;
        }

        if (rebalancear)
            await _mediator.Publish(new RebalanceamentoPorMudancaCestaNotification(novaCesta.Id), ct);

        return new CadastrarCestaResult(novaCesta.Id, rebalancear, removidos, adicionados);
    }
}