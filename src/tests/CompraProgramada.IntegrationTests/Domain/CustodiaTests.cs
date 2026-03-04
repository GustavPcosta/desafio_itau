namespace CompraProgramada.UnitTests.Domain;

public class CustodiaTests
{
    [Fact]
    public void RegistrarCompra_PrimeiraCompra_DeveDefinirPrecoMedio()
    {
        var cust = Custodia.Criar(1, "PETR4");
        cust.RegistrarCompra(8, 35.00m);
        Assert.Equal(8, cust.Quantidade);
        Assert.Equal(35.00m, cust.PrecoMedio);
    }

    [Fact]
    public void RegistrarCompra_SegundaCompra_DeveRecalcularPrecoMedioPonderado()
    {
        // PM = (8 * 35 + 10 * 37) / 18 = (280 + 370) / 18 = 36.11...
        var cust = Custodia.Criar(1, "PETR4");
        cust.RegistrarCompra(8, 35.00m);
        cust.RegistrarCompra(10, 37.00m);

        Assert.Equal(18, cust.Quantidade);
        Assert.Equal(36.11m, Math.Round(cust.PrecoMedio, 2));
    }

    [Fact]
    public void RegistrarVenda_NaoAlteraPrecoMedio()
    {
        var cust = Custodia.Criar(1, "PETR4");
        cust.RegistrarCompra(100, 35.00m);
        cust.RegistrarVenda(50);

        Assert.Equal(50, cust.Quantidade);
        Assert.Equal(35.00m, cust.PrecoMedio); // PM não muda em venda
    }

    [Fact]
    public void RegistrarVenda_QuantidadeInsuficiente_DeveLancarExcecao()
    {
        var cust = Custodia.Criar(1, "PETR4");
        cust.RegistrarCompra(10, 35.00m);

        Assert.Throws<DomainException>(() => cust.RegistrarVenda(20));
    }

    [Fact]
    public void LucroVenda_ComLucro_DeveCalcularCorretamente()
    {
        var cust = Custodia.Criar(1, "VALE3");
        cust.RegistrarCompra(100, 60.00m);
        // Lucro = 100 * (70 - 60) = 1000
        Assert.Equal(1000m, cust.LucroVenda(100, 70.00m));
    }

    [Fact]
    public void LucroVenda_ComPrejuizo_DeveRetornarNegativo()
    {
        var cust = Custodia.Criar(1, "PETR4");
        cust.RegistrarCompra(400, 35.00m);
        // Prejuizo = 400 * (32 - 35) = -1200
        Assert.Equal(-1200m, cust.LucroVenda(400, 32.00m));
    }
}