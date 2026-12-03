namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <param name="Mes">Primeiro dia do mês de competência.</param>
public sealed record MesAcompanhado(DateOnly Mes, decimal Medido, decimal Recebido);
