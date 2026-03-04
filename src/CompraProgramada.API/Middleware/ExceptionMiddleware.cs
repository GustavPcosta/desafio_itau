using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    { _next = next; _logger = logger; }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (Exception ex) { await HandleAsync(ctx, ex); }
    }

    private async Task HandleAsync(HttpContext ctx, Exception ex)
    {
        _logger.LogError(ex, "Erro não tratado");
        var (status, codigo) = ex switch
        {
            DomainException d => (StatusCodes.Status400BadRequest, d.Codigo),
            NotFoundException n => (StatusCodes.Status404NotFound, n.Codigo),
            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR")
        };
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsJsonAsync(new ErroDto(ex.Message, codigo));
    }
}

public record ErroDto(string Erro, string Codigo);