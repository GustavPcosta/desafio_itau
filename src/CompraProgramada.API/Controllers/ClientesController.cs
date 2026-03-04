using Microsoft.AspNetCore.Mvc;
using MediatR;
using CompraProgramada.Application;
using CompraProgramada.Application.Commands.Clientes;
using CompraProgramada.Application.DTOs;
using CompraProgramada.Application.Queries.Clientes;
using CompraProgramada.API.Requests;
namespace CompraProgramada.API.Controllers;

[ApiController]
[Route("api/clientes")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;
    public ClientesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Adesão ao produto de compra programada</summary>
    [HttpPost("adesao")]
    [ProducesResponseType(typeof(AderirProdutoResult), 201)]
    [ProducesResponseType(typeof(ErroDto), 400)]
    public async Task<IActionResult> Aderir([FromBody] AderirProdutoCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(ObterCarteira), new { clienteId = result.ClienteId }, result);
    }

    /// <summary>Saída do produto (mantém posição em custódia)</summary>
    [HttpPost("{clienteId:long}/saida")]
    [ProducesResponseType(typeof(SairProdutoResult), 200)]
    [ProducesResponseType(typeof(ErroDto), 404)]
    public async Task<IActionResult> Sair(long clienteId, CancellationToken ct) =>
        Ok(await _mediator.Send(new SairProdutoCommand(clienteId), ct));

    /// <summary>Altera o valor mensal de aporte</summary>
    [HttpPut("{clienteId:long}/valor-mensal")]
    [ProducesResponseType(typeof(AlterarValorMensalResult), 200)]
    public async Task<IActionResult> AlterarValorMensal(
        long clienteId, [FromBody] AlterarValorMensalRequest req, CancellationToken ct) =>
        Ok(await _mediator.Send(new AlterarValorMensalCommand(clienteId, req.NovoValorMensal), ct));

    /// <summary>Consulta a carteira do cliente com cotações atuais e P/L</summary>
    [HttpGet("{clienteId:long}/carteira")]
    [ProducesResponseType(typeof(CarteiraDto), 200)]
    [ProducesResponseType(typeof(ErroDto), 404)]
    public async Task<IActionResult> ObterCarteira(long clienteId, CancellationToken ct) =>
        Ok(await _mediator.Send(new ObterCarteiraQuery(clienteId), ct));

    /// <summary>Rentabilidade detalhada com histórico de aportes e evolução</summary>
    [HttpGet("{clienteId:long}/rentabilidade")]
    [ProducesResponseType(typeof(RentabilidadeDto), 200)]
    public async Task<IActionResult> ObterRentabilidade(long clienteId, CancellationToken ct) =>
        Ok(await _mediator.Send(new ObterRentabilidadeQuery(clienteId), ct));
}

//public record AlterarValorMensalRequest(decimal NovoValorMensal);