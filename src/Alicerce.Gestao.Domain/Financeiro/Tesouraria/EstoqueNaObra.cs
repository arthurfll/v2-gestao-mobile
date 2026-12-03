namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Último estoque lançado de uma obra.</summary>
public sealed record EstoqueNaObra(string Obra, string Contrato, decimal Valor, DateOnly Mes);
