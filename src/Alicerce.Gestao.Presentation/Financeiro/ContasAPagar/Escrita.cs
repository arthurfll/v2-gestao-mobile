using System.Globalization;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Formatos que só esta tela usa (frontend/src/paginas/contaspagar/desenho.ts).</summary>
internal static class Escrita
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly string[] DiasDaSemana = ["dom", "seg", "ter", "qua", "qui", "sex", "sáb"];

    /// <summary><c>dBR</c>: dia e mês.</summary>
    public static string Dia(DateOnly data) => data.ToString("dd'/'MM", CultureInfo.InvariantCulture);

    public static string DiaComAno(DateOnly data) => data.ToString("dd'/'MM'/'yy", CultureInfo.InvariantCulture);

    public static string DiaDaSemana(DateOnly data) => DiasDaSemana[(int)data.DayOfWeek];

    /// <summary><c>toLocaleString</c> com um máximo de casas.</summary>
    public static string Ate(decimal valor, int casas) =>
        Math.Round(valor, casas, MidpointRounding.AwayFromZero).ToString("#,##0." + new string('#', casas), Cultura);

    public static string Ate(double valor, int casas) => Ate((decimal)valor, casas);

    public static string Plural(int quantidade, string um, string varios) => quantidade == 1 ? um : varios;
}
