namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

public sealed record MesDaBase(DateOnly Mes, decimal Base, bool Bloqueado);
