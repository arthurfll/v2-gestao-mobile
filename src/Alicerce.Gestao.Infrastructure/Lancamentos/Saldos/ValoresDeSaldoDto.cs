using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record ValoresDeSaldoDto(
    [property: JsonPropertyName("lce")] decimal Lce,
    [property: JsonPropertyName("lcg")] decimal Lcg,
    [property: JsonPropertyName("uce")] decimal Uce,
    [property: JsonPropertyName("ucg")] decimal Ucg,
    [property: JsonPropertyName("apb")] decimal Apb,
    [property: JsonPropertyName("apl")] decimal Apl,
    [property: JsonPropertyName("sc")] decimal Sc);
