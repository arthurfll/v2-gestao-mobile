namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="Base">Base percentual acumulada até o mês.</param>
public sealed record MesAcumuladoDaObra(
    DateOnly Mes, decimal Receita, decimal Custo, decimal Base, bool Bloqueado, decimal ReceitaDoMes, decimal CustoDoMes);
