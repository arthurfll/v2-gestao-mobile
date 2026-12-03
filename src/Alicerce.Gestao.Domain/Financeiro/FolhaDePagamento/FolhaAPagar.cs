namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record FolhaAPagar(DateOnly Mes, string Categoria, decimal Valor, DateOnly PrimeiraData);
