using System.Globalization;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Comum;

/// <summary>Porte de <c>lerNumero</c> (frontend/src/formato.ts).</summary>
public static partial class LeitorDeNumero
{
    private const NumberStyles Estilo = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;

    /// <summary>
    /// Aceita "1.234,56", "1234,56", "1234.56", "-358.000" e "R$ 10". Em branco vale zero; devolve
    /// <c>null</c> quando o texto não é número.
    /// </summary>
    public static decimal? Ler(string? texto)
    {
        var limpo = SimboloEEspacos().Replace(texto ?? string.Empty, string.Empty);
        if (limpo.Length == 0)
        {
            return 0m;
        }

        if (limpo.Contains(','))
        {
            limpo = limpo.Replace(".", string.Empty).Replace(',', '.');
        }
        else if (SomenteMilhares().IsMatch(limpo))
        {
            // "358.000" = milhar
            limpo = limpo.Replace(".", string.Empty);
        }

        return decimal.TryParse(limpo, Estilo, CultureInfo.InvariantCulture, out var numero) ? numero : null;
    }

    [GeneratedRegex(@"R\$|\s")]
    private static partial Regex SimboloEEspacos();

    [GeneratedRegex(@"^-?\d{1,3}(\.\d{3})+$")]
    private static partial Regex SomenteMilhares();
}
