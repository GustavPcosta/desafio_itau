using Microsoft.AspNetCore.Mvc;
using MediatR;
using CompraProgramada.Application;
using CompraProgramada.Application.Services;
using CompraProgramada.Application.DTOs;
using CompraProgramada.Application.Queries.Clientes;
namespace CompraProgramada.API.Controllers;

[ApiController]
[Route("api/motor")]
[Produces("application/json")]
public class MotorController : ControllerBase
{
    private readonly MotorCompraService _motor;
    public MotorController(MotorCompraService motor) => _motor = motor;

    /// <summary>Executa compra programada manualmente (para testes e re-execução)</summary>
    [HttpPost("executar-compra")]
    [ProducesResponseType(typeof(ExecutarCompraResult), 200)]
    [ProducesResponseType(typeof(ErroDto), 400)]
    [ProducesResponseType(typeof(ErroDto), 409)]
    public async Task<IActionResult> ExecutarCompra([FromBody] ExecutarCompraRequest req, CancellationToken ct)
    {
        var result = await _motor.ExecutarAsync(req.DataReferencia, ct);
        return Ok(result);
    }
}

public record ExecutarCompraRequest(DateTime DataReferencia);