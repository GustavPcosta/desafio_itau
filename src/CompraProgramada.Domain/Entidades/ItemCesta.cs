using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public class ItemCesta
{
    public long Id { get; private set; }
    public long CestaId { get; private set; }
    public string Ticker { get; private set; } = string.Empty;
    public decimal Percentual { get; private set; }

    protected ItemCesta() { }

    public static ItemCesta Criar(string ticker, decimal percentual) => new()
    {
        Ticker = ticker.ToUpper().Trim(),
        Percentual = percentual
    };
}