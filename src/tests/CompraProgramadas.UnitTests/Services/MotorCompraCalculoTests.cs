namespace CompraProgramada.UnitTests.Services;

/// <summary>
/// Testa a lógica de cálculo do motor sem dependências externas.
/// </summary>
public class MotorCompraCalculoTests
{
    [Fact]
    public void CalcularDistribuicao_DeveDistribuirProporcionalmente()
    {
        // Arrange
        // Cliente A: R$ 1.000 (28,57%), Cliente B: R$ 2.000 (57,14%), Cliente C: R$ 500 (14,29%)
        // PETR4: 30 disponíveis
        var aportes = new Dictionary<string, decimal>
        {
            ["A"] = 1000m, ["B"] = 2000m, ["C"] = 500m
        };
        var total = aportes.Values.Sum();
        var totalDisponivel = 30;

        // Act
        var distribuicoes = aportes
            .ToDictionary(kv => kv.Key, kv => (int)(totalDisponivel * (kv.Value / total)));

        // Assert
        Assert.Equal(8, distribuicoes["A"]);   // truncar(30 * 0.2857) = 8
        Assert.Equal(17, distribuicoes["B"]);  // truncar(30 * 0.5714) = 17
        Assert.Equal(4, distribuicoes["C"]);   // truncar(30 * 0.1429) = 4

        var residuo = totalDisponivel - distribuicoes.Values.Sum();
        Assert.Equal(1, residuo); // 30 - 29 = 1 ação de residuo
    }

    [Fact]
    public void CalcularQuantidadeCompra_DeveTruncar()
    {
        // PETR4: valor = R$ 1.050, cotação = R$ 35 => 30 ações (sem arredondamento)
        // VALE3: valor = R$ 875, cotação = R$ 62 => truncar(14.11) = 14 ações
        Assert.Equal(30, (int)(1050m / 35m));
        Assert.Equal(14, (int)(875m / 62m));
    }

    [Fact]
    public void SepararLoteFracionario_DeveCalcularCorretamente()
    {
        int qtd = 350;
        var lotes = (qtd / 100) * 100;       // 300 (3 lotes)
        var fracionario = qtd % 100;          // 50

        Assert.Equal(300, lotes);
        Assert.Equal(50, fracionario);
    }

    [Fact]
    public void SepararLoteFracionario_QtdMenorQue100_DeveSerTudoFracionario()
    {
        int qtd = 28;
        var lotes = (qtd / 100) * 100;
        var fracionario = qtd % 100;

        Assert.Equal(0, lotes);
        Assert.Equal(28, fracionario);
    }
}