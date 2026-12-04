using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

internal sealed record ContratoDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("nome")] string Nome,
    [property: JsonPropertyName("situacao")] string Situacao,
    [property: JsonPropertyName("valor")] decimal? Valor,
    [property: JsonPropertyName("aditivo")] decimal? Aditivo);
