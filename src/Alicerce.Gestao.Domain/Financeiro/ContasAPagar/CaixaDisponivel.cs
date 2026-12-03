namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Saldo em conta e folga no limite, pelo último saldo lançado.</summary>
public sealed record CaixaDisponivel(decimal EmConta, decimal Folga, DateOnly? Data);
