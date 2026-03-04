using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public enum TipoConta { MASTER, FILHOTE }

public class ContaGrafica
{
    public long Id { get; private set; }
    public long? ClienteId { get; private set; }
    public string NumeroConta { get; private set; } = string.Empty;
    public TipoConta Tipo { get; private set; }
    public DateTime DataCriacao { get; private set; }

    public ICollection<Custodia> Custodias { get; private set; } = new List<Custodia>();

    protected ContaGrafica() { }

    public static ContaGrafica CriarFilhote(long clienteId, string numeroConta) => new()
    {
        ClienteId = clienteId,
        NumeroConta = numeroConta,
        Tipo = TipoConta.FILHOTE,
        DataCriacao = DateTime.UtcNow
    };

    public static ContaGrafica CriarMaster(string numeroConta) => new()
    {
        NumeroConta = numeroConta,
        Tipo = TipoConta.MASTER,
        DataCriacao = DateTime.UtcNow
    };
}