namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>A receber de um contrato e os centros de custo dele no ERP.</summary>
public sealed record ObraAReceber(string Contrato, IReadOnlyList<string> Centros, decimal AReceber);
