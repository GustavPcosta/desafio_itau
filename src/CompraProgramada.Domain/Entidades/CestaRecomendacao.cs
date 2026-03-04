using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public class CestaRecomendacao
{
    public long Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public bool Ativa { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataDesativacao { get; private set; }

    public ICollection<ItemCesta> Itens { get; private set; } = new List<ItemCesta>();

    protected CestaRecomendacao() { }

    public static CestaRecomendacao Criar(string nome, IEnumerable<(string Ticker, decimal Percentual)> itens)
    {
        var lista = itens.ToList();
        if (lista.Count != 5)
            throw new DomainException("A cesta deve conter exatamente 5 ativos.", "QUANTIDADE_ATIVOS_INVALIDA");

        var soma = lista.Sum(i => i.Percentual);
        if (Math.Abs(soma - 100m) > 0.01m)
            throw new DomainException($"A soma dos percentuais deve ser 100%. Soma atual: {soma}%.", "PERCENTUAIS_INVALIDOS");

        var cesta = new CestaRecomendacao
        {
            Nome = nome,
            Ativa = true,
            DataCriacao = DateTime.UtcNow
        };
        cesta.Itens = lista.Select(i => ItemCesta.Criar(i.Ticker, i.Percentual)).ToList();
        return cesta;
    }

    public void Desativar()
    {
        Ativa = false;
        DataDesativacao = DateTime.UtcNow;
    }

    public IEnumerable<string> TickersQueSairam(CestaRecomendacao novaСesta) =>
        Itens.Select(i => i.Ticker).Except(novaСesta.Itens.Select(i => i.Ticker));

    public IEnumerable<string> TickersQueEntraram(CestaRecomendacao novaСesta) =>
        novaСesta.Itens.Select(i => i.Ticker).Except(Itens.Select(i => i.Ticker));
}