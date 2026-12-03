using System.Globalization;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Comum;

/// <summary>
/// Formatações do modelo das telas de análise (frontend/src/paginas/contratos/modelo.ts): <c>brl</c> com o
/// sinal tipográfico, <c>pct</c>, <c>mesBR</c>, <c>eixo</c>, <c>passo</c> e <c>apelido</c>.
/// </summary>
public static partial class Texto
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly string[] Meses = ["jan", "fev", "mar", "abr", "mai", "jun", "jul", "ago", "set", "out", "nov", "dez"];

    public static string Reais(decimal valor) => (valor < 0 ? "−" : string.Empty) + "R$ " + Formato.Numero(Math.Abs(valor));

    /// <summary>Arredonda como o <c>Math.round</c> do navegador: metade sobe.</summary>
    public static string Porcento(decimal razao) => Math.Floor((razao * 100) + 0.5m).ToString("0", Cultura) + "%";

    public static string Numero(decimal valor, int casas = 2) =>
        Math.Round(valor, casas, MidpointRounding.AwayFromZero).ToString("N" + casas, Cultura);

    public static string Mes(DateOnly data) => $"{Meses[data.Month - 1]}/{data.Year % 100:00}";

    public static string Eixo(decimal valor)
    {
        var absoluto = Math.Abs(valor);
        var sinal = valor < 0 ? "−" : string.Empty;
        return absoluto >= 1_000_000m
            ? sinal + Math.Round(absoluto / 1_000_000m, 1, MidpointRounding.AwayFromZero).ToString("#,##0.#", Cultura) + " mi"
            : absoluto >= 1_000m
                ? sinal + Math.Round(absoluto / 1_000m, 0, MidpointRounding.AwayFromZero).ToString("0", Cultura) + " mil"
                : "0";
    }

    /// <summary>Intervalo "redondo" entre as linhas de um eixo que vai até <paramref name="maximo"/>.</summary>
    public static decimal Passo(decimal maximo)
    {
        var bruto = maximo / 4;
        var potencia = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)(bruto == 0 ? 1 : bruto))));
        decimal[] multiplos = [1m, 2m, 2.5m, 5m, 10m];
        foreach (var multiplo in multiplos)
        {
            if (multiplo * potencia >= bruto)
            {
                return multiplo * potencia;
            }
        }

        return 10 * potencia;
    }

    /// <summary>Nome curto de obra para listas estreitas.</summary>
    public static string Apelido(string obra)
    {
        var curto = Rodovia().Replace(Areninha().Replace(obra, string.Empty), "Rod. ");
        curto = Sitio().Replace(curto, string.Empty, 1);
        curto = curto == "INDEPENDENCIA" ? "Independência" : curto;
        return Consorcio().Replace(curto, "Cons. ");
    }

    [GeneratedRegex("^Areninha ")]
    private static partial Regex Areninha();

    [GeneratedRegex("^Pavimentação (da )?Rodovia (em )?")]
    private static partial Regex Rodovia();

    [GeneratedRegex("Sitio ")]
    private static partial Regex Sitio();

    [GeneratedRegex("^Consorcio ")]
    private static partial Regex Consorcio();
}
