using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

internal sealed record TituloDto(
    [property: JsonPropertyName("d")] string D,
    [property: JsonPropertyName("v")] decimal V,
    [property: JsonPropertyName("f")] string F,
    [property: JsonPropertyName("c")] string C,
    [property: JsonPropertyName("g")] string G,
    [property: JsonPropertyName("s")] string S,
    [property: JsonPropertyName("n")] string N,
    [property: JsonPropertyName("h")] string H,
    [property: JsonPropertyName("e")] string E,
    [property: JsonPropertyName("doc")] string Doc,
    [property: JsonPropertyName("empresa")] string? Empresa = null,
    [property: JsonPropertyName("chave_documento")] string? ChaveDocumento = null,
    [property: JsonPropertyName("chave_obrigacao")] string? ChaveObrigacao = null,
    [property: JsonPropertyName("ge")] string? Ge = null,
    [property: JsonPropertyName("cr")] CreditoDto? Cr = null);
