namespace CompraProgramada.UnitTests.Services;

public class CalendarioServiceTests
{
    [Theory]
    [InlineData(2026, 2, 5, true)]   // quinta-feira => dia de compra
    [InlineData(2026, 2, 15, false)] // domingo => NÃO é dia de compra
    [InlineData(2026, 2, 16, true)]  // segunda (próximo útil do dia 15) => dia de compra
    [InlineData(2026, 2, 25, true)]  // quarta-feira => dia de compra
    [InlineData(2026, 2, 6, false)]  // sexta-feira (não é 5/15/25) => NÃO é dia de compra
    public void EhDiaDeCompra_DeveIdentificarCorretamente(int ano, int mes, int dia, bool esperado)
    {
        var data = new DateTime(ano, mes, dia);
        Assert.Equal(esperado, CalendarioService.EhDiaDeCompra(data));
    }
}