namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

public sealed record FaixaDeValor(string Chave, string Rotulo, decimal? Minimo, decimal? Maximo);
