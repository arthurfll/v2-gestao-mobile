using System.Globalization;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Faixa de valor de cada título: faixas prontas ou livre ("Escolher faixa…").</summary>
public static partial class FaixasDeValor
{
    public const string Livre = "livre";

    public static IReadOnlyList<FaixaDeValor> Todas { get; } =
    [
        new("ate1", "até R$ 1 mil", null, 1000), new("ate5", "até R$ 5 mil", null, 5000),
        new("ate10", "até R$ 10 mil", null, 10000), new("ate50", "até R$ 50 mil", null, 50000),
        new("mais50", "acima de R$ 50 mil", 50000, null), new(Livre, "Escolher faixa…", null, null),
    ];

    /// <summary>"5.000", "5000" e "5.000,50"; em branco, negativo ou ilegível = sem limite (<c>numBR</c>).</summary>
    public static decimal? Ler(string? texto)
    {
        var limpo = SimboloEEspacos().Replace(texto ?? string.Empty, string.Empty);
        if (limpo.Length == 0)
        {
            return null;
        }

        limpo = limpo.Contains(',')
            ? limpo.Replace(".", string.Empty).Replace(',', '.')
            : PontoDeMilhar().Replace(limpo, string.Empty);
        const NumberStyles estilo = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
        return decimal.TryParse(limpo, estilo, CultureInfo.InvariantCulture, out var numero) && numero >= 0 ? numero : null;
    }

    [GeneratedRegex(@"[R$\s]")]
    private static partial Regex SimboloEEspacos();

    [GeneratedRegex(@"\.(?=[0-9]{3}([^0-9]|$))")]
    private static partial Regex PontoDeMilhar();
}
