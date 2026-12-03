namespace Alicerce.Gestao.Domain.Inicio;

/// <summary>Entradas menos saídas de um mês; <c>Parcial</c> no mês em andamento.</summary>
public sealed record ResultadoDoMes(DateOnly Mes, decimal Liquido, bool Parcial);
