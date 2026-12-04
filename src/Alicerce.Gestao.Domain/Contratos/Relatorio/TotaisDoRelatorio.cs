namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <summary>Os indicadores do recorte; o indicador ativo não os altera.</summary>
public sealed record TotaisDoRelatorio(
    decimal Total, decimal Medicao, decimal Reajuste, decimal SemProtocolo, decimal Parado, int Quantidade)
{
    public decimal De(IndicadorDoRelatorio indicador) => indicador switch
    {
        IndicadorDoRelatorio.SemProtocolo => SemProtocolo,
        IndicadorDoRelatorio.Parado => Parado,
        IndicadorDoRelatorio.Medicao => Medicao,
        _ => Reajuste,
    };
}
