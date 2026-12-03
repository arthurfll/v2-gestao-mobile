using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <summary>Frases montadas como em frontend/src/paginas/Medicoes.tsx.</summary>
public static class TextosDeMedicao
{
    public static string Competencia(DateOnly data) => data.ToString("MM'/'yyyy", CultureInfo.InvariantCulture);

    public static string NotasLigadas(IReadOnlyList<NotaLigada> notas, decimal? valor)
    {
        var texto = "Notas do Informakon ligadas: " + string.Join(" · ", notas.Select(n => $"nº {n.Numero} ({Formato.Reais(n.Valor)}"
            + (string.IsNullOrEmpty(n.Empenho) ? string.Empty : $" · empenho {n.Empenho}")
            + $" · falta receber {Formato.Reais(n.Aberto)}"
            + (n.Regra == "VALOR" ? " · ligada pelo valor" : n.Regra == "TEXTO" ? " · ligada pelo texto da nota" : string.Empty)
            + ")"));
        var comNota = notas.Sum(n => n.Valor);
        return valor is { } v && comNota < v - 1 ? $"{texto} · ainda sem nota: {Formato.Reais(v - comNota)}" : texto;
    }

    public static string DetalheDaNota(NotaSemMedicao n) =>
        (n.Bm is > 0 ? (n.Tipo == TipoDeMedicao.Reajuste ? "Reajuste · " : string.Empty) + $"BM {n.Bm}" : "nº não informado")
        + (n.Competencia is { } c ? $" · {Competencia(c)}" : string.Empty);
}
