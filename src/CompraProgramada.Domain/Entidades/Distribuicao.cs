using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public class Distribuicao
{
    public long Id { get; private set; }
    public long OrdemCompraId { get; private set; }
    public long CustodiaFilhoteId { get; private set; }
    public string Ticker { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public DateTime DataDistribuicao { get; private set; }

    public decimal ValorOperacao => Quantidade * PrecoUnitario;
    public decimal IRDedoDuro => ValorOperacao * 0.00005m; // 0,005%

    protected Distribuicao() { }

    public static Distribuicao Criar(long ordemId, long custodiaFilhoteId, string ticker, int qtd, decimal preco) => new()
    {
        OrdemCompraId = ordemId,
        CustodiaFilhoteId = custodiaFilhoteId,
        Ticker = ticker,
        Quantidade = qtd,
        PrecoUnitario = preco,
        DataDistribuicao = DateTime.UtcNow
    };
}