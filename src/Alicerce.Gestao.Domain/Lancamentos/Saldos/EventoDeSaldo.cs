namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

public sealed record EventoDeSaldo(
    DateTimeOffset Quando, string Usuario, DateOnly Data, string? Conta, string Campo, decimal? Antes, decimal? Depois);
