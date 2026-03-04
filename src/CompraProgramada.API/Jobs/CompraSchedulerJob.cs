using CompraProgramada.Domain.Interfaces.Services;
using CompraProgramada.Application.Services;
namespace CompraProgramada.API.Jobs;

/// <summary>
/// Background job que roda a cada hora e verifica se é dia de compra programada.
/// </summary>
public class CompraSchedulerJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<CompraSchedulerJob> _logger;

    public CompraSchedulerJob(IServiceScopeFactory scopeFactory, ILogger<CompraSchedulerJob> logger)
    { _scopeFactory = scopeFactory; _logger = logger; }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var agora = DateTime.Now;

            // Executar apenas uma vez por dia, às 10h, em dias de compra
            if (agora.Hour == 10 && agora.Minute < 5 && CalendarioService.EhDiaDeCompra(agora))
            {
                _logger.LogInformation("Iniciando compra programada para {Data}", agora.Date);
                using var scope = _scopeFactory.CreateScope();
                try
                {
                    var motor = scope.ServiceProvider.GetRequiredService<MotorCompraService>();
                    var parser = scope.ServiceProvider.GetRequiredService<ICotahistParser>();
                    var cotacoesPath = scope.ServiceProvider
                        .GetRequiredService<IConfiguration>()["CotacoesPath"] ?? "cotacoes";

                    await parser.CarregarUltimoArquivoAsync(cotacoesPath, ct);
                    await motor.ExecutarAsync(agora.Date, ct);

                    _logger.LogInformation("Compra programada concluída para {Data}", agora.Date);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro na execução do motor de compra");
                }
            }

            await Task.Delay(TimeSpan.FromMinutes(5), ct);
        }
    }
}