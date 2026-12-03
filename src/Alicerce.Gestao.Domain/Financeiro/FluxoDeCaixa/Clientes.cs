using System.Text;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>G90 e Informakon escrevem o mesmo cliente com caixa e acentos diferentes: agrupa pela forma normalizada.</summary>
public static partial class Clientes
{
    public static string Chave(string nome)
    {
        var semAcentos = new string([.. nome.Normalize(NormalizationForm.FormD).Where(c => c is < '\u0300' or > '\u036f')]);
        return Espacos().Replace(semAcentos.ToUpperInvariant(), " ").Trim();
    }

    /// <summary>A escrita de maior valor; nulo quando nenhum lançamento traz o nome.</summary>
    public static string? Nome(IEnumerable<Entrada> entradas) =>
        entradas.Where(e => e.Cliente.Length > 0).GroupBy(e => e.Cliente, StringComparer.Ordinal)
            .OrderByDescending(g => g.Sum(e => e.Valor)).FirstOrDefault()?.Key;

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacos();
}
