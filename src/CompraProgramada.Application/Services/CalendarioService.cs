using MediatR;
using CompraProgramada.Domain.Entities;
using CompraProgramada.Domain.Interfaces.Services;
using CompraProgramada.Domain.Interfaces;
using CompraProgramada.Domain.Interfaces.Repositories;
namespace CompraProgramada.Application.Services;

/// <summary>
/// Determina se uma data é dia de compra programada.
/// Regra: dias úteis >= 5, 15 e 25 de cada mês (seg-sex).
/// </summary>
public static class CalendarioService
{
    private static readonly int[] DiasAlvo = { 5, 15, 25 };

    public static bool EhDiaDeCompra(DateTime data)
    {
        if (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
            return false;
        return DiasAlvo.Any(d => EhDiaUtilSeguinteAoAlvo(data, d));
    }

    private static bool EhDiaUtilSeguinteAoAlvo(DateTime data, int diaAlvo)
    {
        // O dia alvo em si (se for útil)
        var alvo = new DateTime(data.Year, data.Month, diaAlvo);
        if (EhDiaUtil(alvo)) return data.Date == alvo.Date;

        // Caso alvo seja fim de semana, procura próximo dia útil
        var proximo = alvo;
        while (!EhDiaUtil(proximo)) proximo = proximo.AddDays(1);
        return data.Date == proximo.Date;
    }

    public static bool EhDiaUtil(DateTime data) =>
        data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday;

    public static DateTime ProximoDiaDeCompra(DateTime aPartirDe)
    {
        var data = aPartirDe.Date;
        for (var i = 0; i < 31; i++)
        {
            if (EhDiaDeCompra(data)) return data;
            data = data.AddDays(1);
        }
        throw new InvalidOperationException("Nenhuma data de compra encontrada.");
    }
}
