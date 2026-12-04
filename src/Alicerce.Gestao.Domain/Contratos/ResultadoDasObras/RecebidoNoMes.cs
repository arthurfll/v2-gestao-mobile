namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Recebido de obra no caixa, líquido de retenção.</summary>
public sealed record RecebidoNoMes(int Sk, DateOnly Mes, decimal Valor);
