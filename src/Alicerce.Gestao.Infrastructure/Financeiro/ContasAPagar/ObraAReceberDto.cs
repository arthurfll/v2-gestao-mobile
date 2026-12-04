using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

internal sealed record ObraAReceberDto(
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("centros")] List<string> Centros,
    [property: JsonPropertyName("a_receber")] decimal AReceber);
