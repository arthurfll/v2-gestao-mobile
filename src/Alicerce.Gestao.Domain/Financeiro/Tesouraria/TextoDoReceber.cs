using System.Globalization;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>
/// "A receber": ordem das linhas e escrita dos nomes. Porte de frontend/src/paginas/tesouraria/receber.ts.
/// </summary>
public static partial class TextoDoReceber
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private static readonly HashSet<string> Ligacao =
        new(StringComparer.Ordinal) { "de", "da", "do", "das", "dos", "e", "em", "na", "no", "nas", "nos" };

    private static readonly HashSet<string> Maiusculas =
        new(StringComparer.Ordinal) { "II", "III", "IV", "VI", "VII", "VIII", "IX", "XI", "XII", "CE", "CEASA", "DER", "SOP" };

    /// <summary>Primeira letra maiúscula em cada palavra do nome da obra. Siglas e algarismos romanos ficam como
    /// estão; acento que falta no cadastro continua faltando.</summary>
    public static string NomeDaObra(string nome) => Palavra().Replace(nome, m =>
    {
        var palavra = m.Value;
        if (Maiusculas.Contains(palavra))
        {
            return palavra;
        }

        var minuscula = palavra.ToLower(Cultura);
        if (m.Index > 0 && Ligacao.Contains(minuscula))
        {
            return minuscula;
        }

        var todaIgual = palavra == minuscula || palavra == palavra.ToUpper(Cultura);
        return palavra[..1].ToUpper(Cultura) + (todaIgual ? minuscula[1..] : palavra[1..]);
    });

    /// <summary>Competência da mais nova para a mais antiga; no mesmo mês, por obra e depois o BM mais alto.</summary>
    public static IReadOnlyList<ItemAReceber> Ordenar(IEnumerable<ItemAReceber> itens) =>
    [
        .. itens.OrderByDescending(i => i.Competencia)
            .ThenBy(i => NomeDaObra(i.Obra), StringComparer.Create(Cultura, false))
            .ThenByDescending(i => i.Bm ?? 0),
    ];

    /// <summary>Nº oficial: um por linha quando o contrato tem mais de um ("875/2024 e 874/2024").</summary>
    public static string NumeroDoContrato(string? numero)
    {
        var limpo = (numero ?? string.Empty).Trim();
        return limpo.Length == 0 ? "—" : string.Join('\n', Separador().Split(limpo));
    }

    public static string Situacao(ItemAReceber item) => item.Protocolada ? "Protocolada" : "Não protocolada";

    [GeneratedRegex(@"\p{L}+")]
    private static partial Regex Palavra();

    [GeneratedRegex(@"\s+e\s+|\s*;\s*")]
    private static partial Regex Separador();
}
