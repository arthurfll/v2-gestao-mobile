namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record ComparacaoDaEstrutura(
    decimal Total, decimal Escritorio, decimal Equipamentos, decimal? Anterior, int? AnoAnterior, decimal SobreRecebido,
    decimal ValorDoEscritorio, decimal ValorDosEquipamentos, decimal Medido, decimal Parcelamento, decimal Processos,
    decimal Retirada)
{
    /// <summary>TCU, Acórdão 2622/2013: administração central de obra pública, sobre o preço.</summary>
    public static (decimal Minimo, decimal Maximo) FaixaDoTcu { get; } = (0.025m, 0.044m);

    public bool AcimaDoTcu => Escritorio > FaixaDoTcu.Maximo;
}
