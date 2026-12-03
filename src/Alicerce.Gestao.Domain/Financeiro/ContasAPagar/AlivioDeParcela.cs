namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Mês em que a parcela mensal cai porque contratos terminaram.</summary>
public sealed record AlivioDeParcela(DateOnly Mes, decimal Valor, IReadOnlyList<string> Contratos);
