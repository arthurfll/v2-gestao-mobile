using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FluxoDeCaixa;

internal sealed record BeneficiarioDto(
    [property: JsonPropertyName("n")] string N,
    [property: JsonPropertyName("outros")] List<string> Outros,
    [property: JsonPropertyName("ab")] decimal Ab,
    [property: JsonPropertyName("venc")] decimal Venc);
