using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

internal sealed record ObraDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("contrato")] int Contrato,
    [property: JsonPropertyName("nome")] string Nome,
    [property: JsonPropertyName("codigo")] string? Codigo,
    [property: JsonPropertyName("orgao")] string Orgao,
    [property: JsonPropertyName("ativa")] bool Ativa);
