namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Uma barra de "quanto vence".</summary>
/// <param name="Partes">Um valor por prioridade, na ordem de <see cref="Prioridades.Todas"/>.</param>
public sealed record Balde(
    DateOnly De, DateOnly Ate, IReadOnlyList<decimal> Partes, decimal Total, int Quantidade, decimal NoG90,
    decimal NoInformakon, IReadOnlyList<CredorNoValor> MaioresCredores);
