using System.Globalization;

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <param name="Sentido">1 crescente, -1 decrescente.</param>
public sealed record Ordenacao(string Coluna, int Sentido)
{
    private static readonly CompareInfo Comparacao = CultureInfo.GetCultureInfo("pt-BR").CompareInfo;

    /// <summary>Texto como o <c>localeCompare</c> da web: sem diferenciar caixa e acento, números pelo valor.</summary>
    public static int Comparar(object? a, object? b) => (a, b) switch
    {
        (null, null) => 0,
        (null, _) => 1,
        (_, null) => -1,
        (decimal x, decimal y) => x.CompareTo(y),
        _ => Comparacao.Compare(
            Convert.ToString(a, CultureInfo.InvariantCulture), Convert.ToString(b, CultureInfo.InvariantCulture),
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.NumericOrdering),
    };
}
