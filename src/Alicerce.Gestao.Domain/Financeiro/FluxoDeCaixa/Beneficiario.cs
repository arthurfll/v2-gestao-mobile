namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <param name="Nome">O nome de maior valor entre os escritos nos dois ERPs.</param>
/// <param name="EmAberto">Contas a pagar em aberto com ele.</param>
public sealed record Beneficiario(string Nome, IReadOnlyList<string> OutrosNomes, decimal EmAberto, decimal Vencido);
