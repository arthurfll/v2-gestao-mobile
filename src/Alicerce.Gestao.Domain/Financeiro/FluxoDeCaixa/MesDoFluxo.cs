namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <param name="PorBloco">Saídas na ordem de <see cref="BlocosDeSaida.Todos"/>.</param>
/// <param name="Anterior">Mesmo mês do ano anterior, quando a comparação está ligada.</param>
public sealed record MesDoFluxo(DateOnly Mes, decimal Entradas, IReadOnlyList<decimal> PorBloco, MesDoFluxo? Anterior = null)
{
    public decimal Saidas => PorBloco.Sum();

    public decimal Resultado => Entradas - Saidas;
}
