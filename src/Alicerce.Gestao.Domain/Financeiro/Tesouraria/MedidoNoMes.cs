namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Medido líquido da Alicerce em uma competência.</summary>
public sealed record MedidoNoMes(DateOnly Mes, decimal Valor, int Medicoes);
