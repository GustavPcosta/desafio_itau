namespace CompraProgramada.UnitTests.Domain;

public class CestaRecomendacaoTests
{
    private static readonly List<(string, decimal)> CestaValida = new()
    {
        ("PETR4", 30), ("VALE3", 25), ("ITUB4", 20), ("BBDC4", 15), ("WEGE3", 10)
    };

    [Fact]
    public void Criar_ComCincoAtivosESoma100_DeveFuncionar()
    {
        var cesta = CestaRecomendacao.Criar("Top Five Jan", CestaValida);
        Assert.Equal(5, cesta.Itens.Count);
        Assert.True(cesta.Ativa);
    }

    [Fact]
    public void Criar_ComMenosDeCincoAtivos_DeveLancarExcecao()
    {
        var itens = CestaValida.Take(4).ToList();
        var ex = Assert.Throws<DomainException>(() => CestaRecomendacao.Criar("Invalida", itens));
        Assert.Equal("QUANTIDADE_ATIVOS_INVALIDA", ex.Codigo);
    }

    [Fact]
    public void Criar_ComSomaDiferenteDe100_DeveLancarExcecao()
    {
        var itens = new List<(string, decimal)>
        { ("PETR4", 20), ("VALE3", 20), ("ITUB4", 20), ("BBDC4", 20), ("WEGE3", 15) }; // soma = 95
        var ex = Assert.Throws<DomainException>(() => CestaRecomendacao.Criar("Invalida", itens));
        Assert.Equal("PERCENTUAIS_INVALIDOS", ex.Codigo);
    }

    [Fact]
    public void TickersQueSairam_DeveIdentificarAtivosRemovidosCorretamente()
    {
        var antiga = CestaRecomendacao.Criar("Antiga", CestaValida);
        var novos = new List<(string, decimal)>
        { ("PETR4", 25), ("VALE3", 20), ("ITUB4", 20), ("ABEV3", 20), ("RENT3", 15) };
        var nova = CestaRecomendacao.Criar("Nova", novos);

        var saidos = antiga.TickersQueSairam(nova).ToList();
        Assert.Contains("BBDC4", saidos);
        Assert.Contains("WEGE3", saidos);
        Assert.Equal(2, saidos.Count);
    }
}