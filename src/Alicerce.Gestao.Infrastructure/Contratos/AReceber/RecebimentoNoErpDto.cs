using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

/// <summary>GET /api/acompanhamento/recebimentos/{id}.</summary>
internal sealed record RecebimentoNoErpDto(
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("valor")] decimal Valor,
    [property: JsonPropertyName("fonte")] string Fonte,
    [property: JsonPropertyName("base")] string Base,
    [property: JsonPropertyName("titulo")] string? Titulo,
    [property: JsonPropertyName("historico")] string? Historico);
