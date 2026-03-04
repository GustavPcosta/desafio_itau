using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public enum TipoMercado { LOTE, FRACIONARIO }

public class OrdemCompra
{
    public long Id { get; private set; }
    public long ContaMasterId { get; private set; }
    public string Ticker { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public TipoMercado TipoMercado { get; private set; }
    public DateTime DataExecucao { get; private set; }

    public decimal ValorTotal => Quantidade * PrecoUnitario;

    protected OrdemCompra() { }

    public static OrdemCompra Criar(long contaMasterId, string ticker, int qtd, decimal preco, TipoMercado tipo) => new()
    {
        ContaMasterId = contaMasterId,
        Ticker = ticker,
        Quantidade = qtd,
        PrecoUnitario = preco,
        TipoMercado = tipo,
        DataExecucao = DateTime.UtcNow
    };
}
