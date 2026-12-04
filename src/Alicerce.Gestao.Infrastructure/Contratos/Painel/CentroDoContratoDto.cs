using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

internal sealed record CentroDoContratoDto(
    [property: JsonPropertyName("contrato")] int Contrato,
    [property: JsonPropertyName("sk")] int Sk,
    [property: JsonPropertyName("nome")] string Nome,
    [property: JsonPropertyName("origem")] string Origem,
    [property: JsonPropertyName("g90")] string? G90,
    [property: JsonPropertyName("informakon")] string? Informakon);
