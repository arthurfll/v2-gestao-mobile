namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

public sealed record CredorDaDivida(string Credor, decimal Emprestimos, decimal Financiamentos, decimal Limite)
{
    public decimal Total => Emprestimos + Financiamentos + Limite;
}
