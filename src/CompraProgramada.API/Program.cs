using CompraProgramada.Application.Commands.Clientes;
using CompraProgramada.Application.Services;
using CompraProgramada.Infrastructure.Data;
using CompraProgramada.Infrastructure.Messaging;
using CompraProgramada.Infrastructure.Parsers;
using CompraProgramada.Infrastructure.Repositories;
using CompraProgramada.Domain.Interfaces.Repositories;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.API.Middleware;
using Microsoft.EntityFrameworkCore;
using CompraProgramada.Domain.Interfaces.Services;
using CompraProgramada.API.Jobs;

var builder = WebApplication.CreateBuilder(args);

// ── Banco de dados ─────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")),
        x => x.MigrationsAssembly("CompraProgramada.Infrastructure")));

// ── CQRS / MediatR ────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AderirProdutoHandler).Assembly));

// ── Repositories ──────────────────────────────────────────
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IContaGraficaRepository, ContaGraficaRepository>();
builder.Services.AddScoped<ICustodiaRepository, CustodiaRepository>();
builder.Services.AddScoped<ICestaRecomendacaoRepository, CestaRecomendacaoRepository>();
builder.Services.AddScoped<IOrdemCompraRepository, OrdemCompraRepository>();
builder.Services.AddScoped<IDistribuicaoRepository, DistribuicaoRepository>();
builder.Services.AddScoped<IEventoIRRepository, EventoIRRepository>();
builder.Services.AddScoped<ICotacaoRepository, CotacaoRepository>();
builder.Services.AddScoped<IRebalanceamentoRepository, RebalanceamentoRepository>();

// ── Unit of Work ──────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── Domain Services ───────────────────────────────────────
builder.Services.AddScoped<MotorCompraService>();
builder.Services.AddScoped<RebalanceamentoService>();
builder.Services.AddScoped<ICotahistParser, CotahistParser>();

// ── Infraestrutura ────────────────────────────────────────
builder.Services.AddSingleton<IKafkaPublisher, KafkaPublisher>();

// ── Background Jobs ───────────────────────────────────────
builder.Services.AddHostedService<CompraSchedulerJob>();

// ── API ───────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Compra Programada — Itaú Corretora", Version = "v1" });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// ── Migrations automáticas ────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Compra Programada v1"));
app.UseHttpsRedirection();
app.MapControllers();
app.Run();