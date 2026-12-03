namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Caixa pago no mês, por categoria e local (campo <c>mes</c> de <c>/api/folha</c>).</summary>
public sealed record ValorMensal(DateOnly Mes, string Categoria, string Local, decimal Valor);
