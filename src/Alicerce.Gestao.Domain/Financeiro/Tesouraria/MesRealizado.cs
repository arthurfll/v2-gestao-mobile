namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

public sealed record MesRealizado(DateOnly Mes, decimal Entradas, decimal Saidas);
