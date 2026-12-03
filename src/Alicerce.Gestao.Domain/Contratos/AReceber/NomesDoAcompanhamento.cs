using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>Nomes curtos de frontend/src/paginas/acompanhamento/desenho.ts.</summary>
public static partial class NomesDoAcompanhamento
{
    /// <summary>O <c>apelido</c> deste painel, que não abrevia "Consorcio" como o das outras telas.</summary>
    public static string Apelido(string obra)
    {
        var curto = Rodovia().Replace(Areninha().Replace(obra, string.Empty), "Rod. ");
        curto = Sitio().Replace(curto, string.Empty, 1);
        return curto == "INDEPENDENCIA" ? "Independência" : curto;
    }

    public static string Curto(string obra) => PrefixoDeRodovia().Replace(Apelido(obra), string.Empty);

    public static string Status(string status) => status.Replace(" (duplicado)", string.Empty, StringComparison.Ordinal);

    /// <summary>A unidade sem o "SOP/" e sem o detalhamento depois do traço.</summary>
    public static string Unidade(string unidade) => Status(Detalhe().Replace(PrefixoDaSop().Replace(unidade, string.Empty), string.Empty, 1));

    [GeneratedRegex("^Areninha ")]
    private static partial Regex Areninha();

    [GeneratedRegex("^Pavimentação (da )?Rodovia (em )?")]
    private static partial Regex Rodovia();

    [GeneratedRegex("Sitio ")]
    private static partial Regex Sitio();

    [GeneratedRegex(@"^Rod\. ")]
    private static partial Regex PrefixoDeRodovia();

    [GeneratedRegex("^SOP/")]
    private static partial Regex PrefixoDaSop();

    [GeneratedRegex(" - .*")]
    private static partial Regex Detalhe();
}
