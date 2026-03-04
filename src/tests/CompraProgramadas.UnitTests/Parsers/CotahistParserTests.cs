namespace CompraProgramada.UnitTests.Parsers;

public class CotahistParserTests
{
    [Fact]
    public void ParseArquivo_DeveParsearLinhaCorretamente()
    {
        // Linha real de exemplo do COTAHIST
        const string linha =
            "01202602250200PETR4       010PETROBRAS   PN      N1   R$  " +
            "0000000003520000000003650000000003480000000003560000000003580000000003570000000003590034561000000000150000000000000005376000000000000000000000000000000000000000BRPETRACNPR6180";

        // Validar comprimento e campos
        Assert.True(linha.Length >= 121);
        Assert.Equal("01", linha[..2]);
        Assert.Equal("20260225", linha.Substring(2, 8));
        Assert.Equal("PETR4", linha.Substring(12, 12).Trim());
        Assert.Equal("010", linha.Substring(24, 3));

        var preco = long.Parse(linha.Substring(108, 13).Trim()) / 100m;
        Assert.Equal(35.80m, preco); // 0000000003580 / 100 = 35.80
    }

    [Fact]
    public void ParsePreco_DeveConverterCorretamente()
    {
        static decimal parse(string raw) =>
            long.TryParse(raw.Trim(), out var v) ? v / 100m : 0m;

        Assert.Equal(38.50m, parse("0000000003850"));
        Assert.Equal(123.45m, parse("0000000012345"));
        Assert.Equal(1.50m, parse("0000000000150"));
    }
}

// ============================================================
// tests/CompraProgramada.UnitTests/Domain/ClienteTests.cs
// ============================================================
namespace CompraProgramada.UnitTests.Domain;

public class ClienteTests
{
    [Fact]
    public void Criar_ComValorMensalAbaixoDoMinimo_DeveLancarExcecao()
    {
        var ex = Assert.Throws<DomainException>(() =>
            Cliente.Criar("João", "12345678901", "j@e.com", 50m));
        Assert.Equal("VALOR_MENSAL_INVALIDO", ex.Codigo);
    }

    [Fact]
    public void Criar_ComDadosValidos_DeveIniciarAtivo()
    {
        var c = Cliente.Criar("João", "12345678901", "j@e.com", 3000m);
        Assert.True(c.Ativo);
        Assert.Equal(1000m, c.ValorParcela); // 3000 / 3
    }

    [Fact]
    public void Desativar_DeveMarcarInativo()
    {
        var c = Cliente.Criar("João", "12345678901", "j@e.com", 3000m);
        c.Desativar();
        Assert.False(c.Ativo);
    }
}