namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Líquido recebido por centro, mês e tipo, fechado em centavos uma vez só pelo servidor.</summary>
public sealed record LiquidoRecebido(int Sk, DateOnly Mes, string? Tipo, decimal Liquido);
