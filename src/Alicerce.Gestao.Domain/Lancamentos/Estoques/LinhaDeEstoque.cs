namespace Alicerce.Gestao.Domain.Lancamentos.Estoques;

public sealed record LinhaDeEstoque(int ObraId, decimal Valor, string? Observacao);
