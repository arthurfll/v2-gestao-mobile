using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FluxoDeCaixa;

/// <summary>GET /api/fluxo (backend/app/rotas/fluxo.py): obra, grupo e subgrupo vêm como índices.</summary>
internal sealed record FluxoDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("p")] List<JsonElement> P,
    [property: JsonPropertyName("e")] List<JsonElement> E,
    [property: JsonPropertyName("f")] Dictionary<string, BeneficiarioDto> F,
    [property: JsonPropertyName("obras")] List<string> Obras,
    [property: JsonPropertyName("grupos")] List<string> Grupos,
    [property: JsonPropertyName("subs")] List<string> Subs,
    [property: JsonPropertyName("centros_excluidos")] List<string> CentrosExcluidos);
