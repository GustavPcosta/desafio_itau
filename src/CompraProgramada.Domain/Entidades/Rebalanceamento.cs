using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public enum TipoRebalanceamento { MUDANCA_CESTA, DESVIO }

public class Rebalanceamento
{
    public long Id { get; private set; }
    public long ClienteId { get; private set; }
    public TipoRebalanceamento Tipo { get; private set; }
    public string TickerVendido { get; private set; } = string.Empty;
    public string TickerComprado { get; private set; } = string.Empty;
    public decimal ValorVenda { get; private set; }
    public DateTime DataRebalanceamento { get; private set; }

    protected Rebalanceamento() { }

    public static Rebalanceamento Criar(long clienteId, TipoRebalanceamento tipo,
        string tickerVendido, string tickerComprado, decimal valorVenda) => new()
    {
        ClienteId = clienteId,
        Tipo = tipo,
        TickerVendido = tickerVendido,
        TickerComprado = tickerComprado,
        ValorVenda = valorVenda,
        DataRebalanceamento = DateTime.UtcNow
    };
}