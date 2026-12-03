namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

public sealed record LimiteBancario(string Banco, string Empresa, decimal Limite, decimal Usado, DateOnly Data);
