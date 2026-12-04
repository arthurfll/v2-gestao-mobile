using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record EstoqueNaObraDto(
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("v")] decimal V,
    [property: JsonPropertyName("mes")] string Mes);
