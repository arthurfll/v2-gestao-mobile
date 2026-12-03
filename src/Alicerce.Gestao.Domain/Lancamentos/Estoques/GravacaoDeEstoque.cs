namespace Alicerce.Gestao.Domain.Lancamentos.Estoques;

public sealed record GravacaoDeEstoque(DateOnly Mes, IReadOnlyList<LinhaDeEstoque> Linhas);
