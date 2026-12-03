namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Contas lançadas de uma das 13 semanas.</summary>
public sealed record SemanaAPagar(decimal Adiavel, decimal NaoAdiavel);
