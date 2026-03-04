namespace CompraProgramada.UnitTests.Domain;

public class EventoIRTests
{
    [Fact]
    public void CriarDedoDuro_DeveCalcular0005PorCento()
    {
        // IR dedo-duro = 280 * 0.005% = 0.014
        var ev = EventoIR.CriarDedoDuro(1, 280m);
        Assert.Equal(0.014m, ev.ValorIR);
    }

    [Fact]
    public void CriarIRVenda_ComLucroPositivo_DeveCalcular20Porcento()
    {
        // IR venda = 3100 * 20% = 620
        var ev = EventoIR.CriarIRVenda(2, 3100m);
        Assert.Equal(620m, ev.ValorIR);
    }

    [Fact]
    public void CriarIRVenda_ComPrejuizo_DeveRetornarIRZero()
    {
        var ev = EventoIR.CriarIRVenda(3, -600m);
        Assert.Equal(0m, ev.ValorIR);
    }
}