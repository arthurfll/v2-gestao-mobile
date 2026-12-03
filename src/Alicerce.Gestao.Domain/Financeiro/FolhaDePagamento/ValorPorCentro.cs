namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record ValorPorCentro(DateOnly Mes, string Centro, string Categoria, decimal Valor);
