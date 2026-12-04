using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record TotaisDto(
    [property: JsonPropertyName("total")] decimal Total,
    [property: JsonPropertyName("medicao")] decimal Medicao,
    [property: JsonPropertyName("reajuste")] decimal Reajuste,
    [property: JsonPropertyName("sem_protocolo")] decimal SemProtocolo,
    [property: JsonPropertyName("parado60")] decimal Parado,
    [property: JsonPropertyName("qtd")] int Quantidade);
