namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Previsão de caixa para nov–dez do ano corrente (13º e férias).</summary>
public sealed record PicoDoDecimo(
    decimal Previsto, decimal LancadoNoErp, decimal SegundaParcela, decimal Ferias, decimal PrimeiraParcela,
    decimal FeriasDoAnoAnterior, decimal FatorDeSalario, decimal PlrDeDezembroAnterior)
{
    public bool PoucoLancado => LancadoNoErp < Previsto * 0.5m;
}
