namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="Base">Base percentual do mês.</param>
public sealed record MesDaObra(DateOnly Mes, decimal Receita, Custos Custos, decimal Base, bool Bloqueado);
