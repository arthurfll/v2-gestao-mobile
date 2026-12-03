using System.Globalization;

namespace Alicerce.Gestao.Domain.Comum;

/// <summary>Porte de <c>brl</c>, <c>num2</c>, <c>dataBR</c> e <c>dataHoraBR</c> (frontend/src/formato.ts).</summary>
public static class Formato
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    public static string Reais(decimal valor) => (valor < 0 ? "-" : string.Empty) + "R$ " + Numero(Math.Abs(valor));

    public static string Numero(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero).ToString("#,##0.00", Cultura);

    public static string Data(DateOnly data) => data.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture);

    /// <summary>Instante em UTC, convertido para o fuso da empresa só na exibição.</summary>
    public static string DataHora(DateTimeOffset instante) =>
        FusoDaEmpresa.Converter(instante).ToString("dd'/'MM', 'HH':'mm", CultureInfo.InvariantCulture);
}
