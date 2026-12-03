namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Gasto dos últimos meses fechados e a média por semana sem dívida.</summary>
public sealed record BaseDeGasto(
    IReadOnlyList<SaidaDoMes> Meses, int Dias, decimal Saidas, decimal Divida, decimal PorSemana);
