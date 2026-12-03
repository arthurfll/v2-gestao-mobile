namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Crédito de empréstimo que entrou no caixa.</summary>
public sealed record CreditoNoCaixa(string Fornecedor, DateOnly Data, decimal Valor);
