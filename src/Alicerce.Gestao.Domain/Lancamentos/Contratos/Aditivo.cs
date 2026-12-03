namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <param name="Valor">Negativo em supressão.</param>
public sealed record Aditivo(int Id, int? Numero, DateOnly? Data, decimal Valor, string? Descricao);
