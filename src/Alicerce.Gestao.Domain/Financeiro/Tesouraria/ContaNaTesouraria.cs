namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Uma conta no último dia de saldo bancário lançado.</summary>
public sealed record ContaNaTesouraria(
    string Empresa, string Banco, string Descricao, decimal LimiteTotal, decimal LimiteUtilizado,
    decimal AplicadoLivre, decimal AplicadoBloqueado, decimal SaldoEmConta, DateOnly Data);
