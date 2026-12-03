namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Pago e a pagar de um mês; vencidas sem baixa entram no mês corrente.</summary>
public sealed record MesDeParcelas(
    DateOnly Mes, decimal EmprestimosPagos, decimal FinanciamentosPagos, decimal EmprestimosAPagar,
    decimal FinanciamentosAPagar, decimal Vencidas)
{
    public decimal Total => EmprestimosPagos + FinanciamentosPagos + EmprestimosAPagar + FinanciamentosAPagar;
}
