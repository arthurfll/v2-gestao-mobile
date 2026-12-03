using System.Globalization;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Os quatro indicadores do topo: só os contratos ativos, qualquer que seja o filtro.</summary>
public sealed record IndicadoresDeContratos(int Ativos, decimal ValorAtualizado, decimal Aditivos, int SemCentro)
{
    // Com ponto decimal, como o toFixed(1) da web. Sem valor original não há percentual.
    public string SobreOOriginal => ValorAtualizado == 0 || ValorAtualizado == Aditivos ? string.Empty
        : Math.Round(Aditivos / (ValorAtualizado - Aditivos) * 100, 1, MidpointRounding.AwayFromZero)
            .ToString("0.0", CultureInfo.InvariantCulture) + "% sobre o original";

    public static IndicadoresDeContratos De(IEnumerable<ResumoDeContrato> contratos)
    {
        var ativos = contratos.Where(k => k.Situacao == SituacaoDoContrato.Ativa).ToList();
        return new(
            ativos.Count, ativos.Sum(k => k.ValorAtualizado), ativos.Sum(k => k.Aditivos), ativos.Count(k => k.Centros.Count == 0));
    }
}
