namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

public sealed record SemanaRealizada(DateOnly Inicio, decimal Entradas, decimal Saidas);
