namespace Alicerce.Gestao.Domain.Inicio;

/// <summary>O que GET /api/painel/inicio dá às portas. Compras é nulo para quem não vê Compras.</summary>
public sealed record NumerosDoInicio(DateOnly Hoje, ResumoCompras? Compras);
