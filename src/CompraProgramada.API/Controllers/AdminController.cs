using Microsoft.AspNetCore.Mvc;
using MediatR;
using CompraProgramada.Application;
using CompraProgramada.Application.Commands.Cestas;
using CompraProgramada.Application.Queries.Admin;
using CompraProgramada.Application.Queries.Clientes;
using CompraProgramada.API.Requests;
namespace CompraProgramada.API.Controllers;

[ApiController]
[Route("api/admin")]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminController(IMediator mediator) => _mediator = mediator;

    /// <summary>Cadastra ou altera a cesta Top Five. Dispara rebalanceamento automático se houver cesta anterior.</summary>
    [HttpPost("cesta")]
    [ProducesResponseType(typeof(CadastrarCestaResult), 201)]
    [ProducesResponseType(typeof(ErroDto), 400)]
    public async Task<IActionResult> CadastrarCesta([FromBody] CadastrarCestaCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);
        return StatusCode(201, result);
    }

    /// <summary>Retorna a cesta ativa com cotações atuais</summary>
    [HttpGet("cesta/atual")]
    [ProducesResponseType(typeof(CestaAtualDto), 200)]
    [ProducesResponseType(typeof(ErroDto), 404)]
    public async Task<IActionResult> ObterCestaAtual(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObterCestaAtualQuery(), ct));

    /// <summary>Histórico de todas as cestas (ativas e desativadas)</summary>
    [HttpGet("cesta/historico")]
    [ProducesResponseType(typeof(HistoricoCestasDto), 200)]
    public async Task<IActionResult> HistoricoCestas(CancellationToken ct) =>
        Ok(await _mediator.Send(new ListarHistoricoCestasQuery(), ct));

    /// <summary>Consulta custódia master (residuos)</summary>
    [HttpGet("conta-master/custodia")]
    [ProducesResponseType(typeof(CustodiaMasterDto), 200)]
    public async Task<IActionResult> ObterCustodiaMaster(CancellationToken ct) =>
        Ok(await _mediator.Send(new ObterCustodiaMasterQuery(), ct));
}
//public record AlterarValorMensalRequest(decimal NovoValorMensal);