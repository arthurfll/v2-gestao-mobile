namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Uma linha de "para onde vai".</summary>
/// <param name="Chave">Prioridade, grupo, chave do credor ou obra, conforme a dimensão.</param>
public sealed record ParteDoGasto(string Chave, IReadOnlyList<decimal> Partes, decimal Total);
