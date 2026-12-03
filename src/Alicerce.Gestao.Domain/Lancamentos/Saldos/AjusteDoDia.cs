namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <param name="Id">Nulo enquanto o ajuste não foi gravado.</param>
public sealed record AjusteDoDia(int? Id, string Descricao, decimal Valor);
