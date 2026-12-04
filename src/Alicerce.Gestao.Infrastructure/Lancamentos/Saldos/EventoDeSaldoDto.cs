using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record EventoDeSaldoDto(
    [property: JsonPropertyName("quando")] string Quando,
    [property: JsonPropertyName("usuario")] string Usuario,
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("conta")] string? Conta,
    [property: JsonPropertyName("campo")] string Campo,
    [property: JsonPropertyName("antes")] decimal? Antes,
    [property: JsonPropertyName("depois")] decimal? Depois);
