using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record ContratoDoAcompanhamentoDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("nome")] string Nome,
    [property: JsonPropertyName("valor_atualizado")] decimal? ValorAtualizado,
    [property: JsonPropertyName("medido_bruto")] decimal MedidoBruto,
    [property: JsonPropertyName("medido")] decimal Medido,
    [property: JsonPropertyName("recebido")] decimal Recebido);
