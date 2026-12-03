using System.Globalization;

namespace Alicerce.Gestao.Domain.Comum;

public static class Moeda
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>"R$ 2,6 mi", "R$ 420 mil" (porte de <c>comp</c>, frontend/src/paginas/contratos/modelo.ts).</summary>
    public static string Compacto(decimal valor, int casas = 2)
    {
        var absoluto = Math.Abs(valor);
        var sinal = valor < 0 ? "−" : string.Empty;
        if (absoluto >= 1_000_000m)
        {
            var milhoes = Math.Round(absoluto / 1_000_000m, casas, MidpointRounding.AwayFromZero);
            return $"{sinal}R$ {milhoes.ToString("#,##0." + new string('#', casas), Cultura)} mi";
        }

        if (absoluto >= 1_000m)
        {
            var milhares = Math.Round(absoluto / 1_000m, 0, MidpointRounding.AwayFromZero);
            return $"{sinal}R$ {milhares.ToString("#,##0", Cultura)} mil";
        }

        return $"{sinal}R$ {Math.Round(absoluto, 0, MidpointRounding.AwayFromZero).ToString("0", Cultura)}";
    }
}
