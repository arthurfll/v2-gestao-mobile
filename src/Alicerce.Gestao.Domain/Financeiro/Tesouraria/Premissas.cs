namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <param name="Base">Meses da média de gasto, sem dívida.</param>
/// <param name="Medicao">Medição líquida da Alicerce por mês, em milhões de reais.</param>
/// <param name="Semanas">Em quantas semanas se pagam os atrasados escolhidos.</param>
public sealed record Premissas(int Base, decimal Medicao, PagamentoDeAtrasados Atrasados, int Semanas);
