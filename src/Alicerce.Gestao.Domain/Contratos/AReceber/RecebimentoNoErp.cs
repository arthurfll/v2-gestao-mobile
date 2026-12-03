namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>Item de <c>GET /api/acompanhamento/recebimentos/{id}</c>.</summary>
public sealed record RecebimentoNoErp(DateOnly Data, decimal Valor, string Fonte, string Base, string? Titulo, string? Historico);
