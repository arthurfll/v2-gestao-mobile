namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Parcelas de dívida pagas em um mês, já com o tipo pela regra do crédito (no servidor).</summary>
public sealed record PagamentoDeDivida(DateOnly Mes, string Fornecedor, string Grupo, decimal Valor);
