using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

internal sealed record CidadeDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("cidade")] string Cidade);
