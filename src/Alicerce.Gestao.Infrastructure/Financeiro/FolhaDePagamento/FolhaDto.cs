using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FolhaDePagamento;

/// <summary>GET /api/folha (backend/app/rotas/folha.py).</summary>
internal sealed record FolhaDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("mes")] List<JsonElement> Mes,
    [property: JsonPropertyName("folha_centro")] List<JsonElement> FolhaCentro,
    [property: JsonPropertyName("contrato_centro")] List<JsonElement> ContratoCentro,
    [property: JsonPropertyName("medido")] List<JsonElement> Medido,
    [property: JsonPropertyName("a_pagar")] List<JsonElement> APagar,
    [property: JsonPropertyName("lanc")] List<JsonElement> Lanc,
    [property: JsonPropertyName("centros_excluidos")] List<string> CentrosExcluidos,
    [property: JsonPropertyName("d13")] Dictionary<string, JsonElement> D13);
