using System.Globalization;
using System.Text.RegularExpressions;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <summary>Formatações próprias do modelo de contratos (<c>unid</c>, <c>dBR</c>, frontend/src/paginas/contratos/modelo.ts).</summary>
public static partial class TextosDeContratos
{
    /// <summary>"SOP/DIRETORIA - Gerência de Obras" vira "DIRETORIA · Obras"; nulo quando em branco.</summary>
    public static string? Unidade(string? unidade) =>
        string.IsNullOrEmpty(unidade) ? null : Cargo().Replace(PrefixoDaSop().Replace(unidade, string.Empty), " · ", 1);

    public static string DiaEMes(DateOnly data) => data.ToString("dd'/'MM", CultureInfo.InvariantCulture);

    /// <summary>Valor compacto sem o "R$ ", para colunas estreitas.</summary>
    public static string SemSimbolo(decimal valor, int casas = 2) =>
        Moeda.Compacto(valor, casas).Replace("R$ ", string.Empty, StringComparison.Ordinal);

    public static string Plural(int quantidade, string um, string varios) => $"{quantidade} {(quantidade == 1 ? um : varios)}";

    /// <summary>"BM 7", com travessão quando a medição não tem número.</summary>
    public static string Bm(int? numero) => "BM " + (numero?.ToString(CultureInfo.InvariantCulture) ?? "—");

    [GeneratedRegex("^SOP/")]
    private static partial Regex PrefixoDaSop();

    [GeneratedRegex(" - (Diretoria|Gerência) (de |da |do )?")]
    private static partial Regex Cargo();
}
