namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <param name="Divida">Parte das saídas que é parcela de empréstimo ou financiamento.</param>
public sealed record SaidaDoMes(DateOnly Mes, decimal Saidas, decimal Divida);
