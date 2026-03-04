using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public class Custodia
{
    public long Id { get; private set; }
    public long ContaGraficaId { get; private set; }
    public string Ticker { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }
    public decimal PrecoMedio { get; private set; }
    public DateTime DataUltimaAtualizacao { get; private set; }

    protected Custodia() { }

    public static Custodia Criar(long contaGraficaId, string ticker) => new()
    {
        ContaGraficaId = contaGraficaId,
        Ticker = ticker,
        Quantidade = 0,
        PrecoMedio = 0,
        DataUltimaAtualizacao = DateTime.UtcNow
    };

    /// <summary>
    /// Registra compra e recalcula preço médio ponderado.
    /// PM = (QtdAnterior * PMAnterior + QtdNova * PrecoNova) / (QtdAnterior + QtdNova)
    /// </summary>
    public void RegistrarCompra(int qtd, decimal preco)
    {
        if (qtd <= 0) throw new DomainException("Quantidade inválida.");
        PrecoMedio = Quantidade == 0
            ? preco
            : (Quantidade * PrecoMedio + qtd * preco) / (Quantidade + qtd);
        Quantidade += qtd;
        DataUltimaAtualizacao = DateTime.UtcNow;
    }

    /// <summary>
    /// Registra venda. Preço médio NÃO se altera em vendas.
    /// </summary>
    public void RegistrarVenda(int qtd)
    {
        if (qtd > Quantidade)
            throw new DomainException($"Saldo insuficiente para venda de {Ticker}.");
        Quantidade -= qtd;
        DataUltimaAtualizacao = DateTime.UtcNow;
    }

    public decimal ValorAtual(decimal cotacaoAtual) => Quantidade * cotacaoAtual;
    public decimal PL(decimal cotacaoAtual) => (cotacaoAtual - PrecoMedio) * Quantidade;
    public decimal LucroVenda(int qtdVendida, decimal precoVenda) => (precoVenda - PrecoMedio) * qtdVendida;
}
