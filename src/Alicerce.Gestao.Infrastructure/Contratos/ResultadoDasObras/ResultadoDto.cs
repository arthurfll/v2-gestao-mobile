using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.ResultadoDasObras;

/// <summary>GET /api/resultado (backend/app/rotas/resultado.py). Quase tudo vem em arrays posicionais.</summary>
internal sealed record ResultadoDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("restrito")] bool Restrito,
    [property: JsonPropertyName("contratos")] List<JsonElement> Contratos,
    [property: JsonPropertyName("centros")] Dictionary<string, JsonElement> Centros,
    [property: JsonPropertyName("med")] List<JsonElement> Medicoes,
    [property: JsonPropertyName("eco")] List<JsonElement> Economico,
    [property: JsonPropertyName("pago")] List<JsonElement> Pagos,
    [property: JsonPropertyName("rec")] List<JsonElement> Recebidos,
    [property: JsonPropertyName("apagar")] Dictionary<string, JsonElement> APagar,
    [property: JsonPropertyName("forn")] List<JsonElement> Fornecedores,
    [property: JsonPropertyName("centros_excluidos")] List<string> CentrosExcluidos,
    [property: JsonPropertyName("eventos")] List<JsonElement>? Eventos = null,
    [property: JsonPropertyName("eventos_agg")] List<JsonElement>? LiquidosRecebidos = null,
    [property: JsonPropertyName("conciliacao")] List<JsonElement>? Conciliacao = null,
    [property: JsonPropertyName("estoque")] List<JsonElement>? Estoque = null);
