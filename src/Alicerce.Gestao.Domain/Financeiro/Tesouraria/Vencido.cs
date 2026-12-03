namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Vencidos e não pagos, agregados pelo servidor.</summary>
public sealed record Vencido(string Fonte, string Idade, bool NaoAdiavel, decimal Valor);
