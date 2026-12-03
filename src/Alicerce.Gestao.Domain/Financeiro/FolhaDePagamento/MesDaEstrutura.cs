namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record MesDaEstrutura(
    DateOnly Mes, bool Parcial, decimal Escritorio, decimal GastoUnico, decimal Equipamentos, decimal InssDoEscritorio,
    decimal Medido, decimal? SobreMedidoTotal, decimal? SobreMedidoEscritorio)
{
    public decimal Total => Escritorio + GastoUnico + Equipamentos;
}
