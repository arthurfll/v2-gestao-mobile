namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Resultado que começa em zero em 1º de janeiro (não é saldo bancário), mês a mês até o corrente.</summary>
public sealed record AcumuladoNoAno(int Ano, IReadOnlyList<decimal> Atual, IReadOnlyList<decimal> Anterior);
