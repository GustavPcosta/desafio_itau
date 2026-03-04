using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public class Cotacao
{
    public long Id { get; private set; }
    public DateTime DataPregao { get; private set; }
    public string Ticker { get; private set; } = string.Empty;
    public decimal PrecoAbertura { get; private set; }
    public decimal PrecoFechamento { get; private set; }
    public decimal PrecoMaximo { get; private set; }
    public decimal PrecoMinimo { get; private set; }

    protected Cotacao() { }

    public static Cotacao Criar(DateTime dataPregao, string ticker, decimal abertura,
        decimal fechamento, decimal maximo, decimal minimo) => new()
    {
        DataPregao = dataPregao,
        Ticker = ticker.Trim(),
        PrecoAbertura = abertura,
        PrecoFechamento = fechamento,
        PrecoMaximo = maximo,
        PrecoMinimo = minimo
    };
}