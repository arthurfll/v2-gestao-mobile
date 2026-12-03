namespace Alicerce.Gestao.Domain.Lancamentos.Cadastros;

/// <summary>
/// Centro de custo do DataMart e de qual ERP ele vem (frontend/src/erp.tsx): ANTIGO/ARENINHA = G90 (código
/// numérico), NOVO = Informakon (ex.: ALI.01.0005), AMBOS = unificado nos dois.
/// </summary>
/// <param name="ContratoId">Contrato a que o centro já pertence; nulo quando está livre.</param>
public sealed record CentroDeCusto(
    int Sk, string Nome, string? Origem = null, string? G90 = null, string? Informakon = null,
    int? ContratoId = null, string? Contrato = null, string? Nucleo = null)
{
    public bool EhG90 => Origem != "NOVO";

    public bool EhInformakon => Origem is "AMBOS" or "NOVO";

    public string RotuloG90 => Codigo(G90) is { } c ? $"G90 {c}" : "G90";

    public string RotuloInformakon => string.IsNullOrEmpty(Informakon) ? "Informakon" : $"Informakon {Informakon}";

    /// <summary>Porte de <c>textoErp</c>.</summary>
    public string TextoErp => Origem == "AMBOS" ? $"{RotuloG90} + {RotuloInformakon}"
        : Origem == "NOVO" ? RotuloInformakon : RotuloG90;

    private static string? Codigo(string? g90)
    {
        if (string.IsNullOrEmpty(g90))
        {
            return null;
        }

        var i = g90.IndexOf("AREN#", StringComparison.Ordinal);
        return i < 0 ? g90 : g90.Remove(i, 5);
    }
}
