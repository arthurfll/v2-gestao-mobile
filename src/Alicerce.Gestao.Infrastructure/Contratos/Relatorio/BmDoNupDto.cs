using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record BmDoNupDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("saldo")] decimal Saldo);
