namespace Alicerce.Gestao.Domain.Lancamentos.Estoques;

/// <param name="Valor">Nulo = não lançado no mês, diferente de zero (obra sem estoque).</param>
public sealed record ObraNoEstoque(
    int Id, string Obra, string Contrato, bool Ativa, decimal? Valor, string? Observacao, decimal? Anterior,
    DateOnly? MesAnterior);
