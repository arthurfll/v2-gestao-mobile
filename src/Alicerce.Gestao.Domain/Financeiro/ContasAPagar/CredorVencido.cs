namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <param name="Faixas">Até 7 dias, 8 a 30, 31 a 90 e mais de 90, nesta ordem.</param>
public sealed record CredorVencido(
    string Credor, IReadOnlyList<decimal> Faixas, decimal Total, int Quantidade, decimal NoG90, decimal NoInformakon);
