namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>O que o usuário escolheu em Empréstimos e financiamentos.</summary>
public sealed record EstadoDaDivida
{
    public const string SoLimite = "LIM";

    /// <summary>Nulo (tudo), um grupo de dívida ou <see cref="SoLimite"/>.</summary>
    public string? Tipo { get; init; }

    public string? Credor { get; init; }

    public Ordenacao Ordem { get; init; } = new("saldo", -1);
}
