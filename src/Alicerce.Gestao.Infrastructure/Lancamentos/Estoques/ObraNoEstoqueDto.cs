using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

internal sealed record ObraNoEstoqueDto(
    [property: JsonPropertyName("obra_id")] int ObraId,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("ativa")] bool Ativa,
    [property: JsonPropertyName("valor")] decimal? Valor,
    [property: JsonPropertyName("observacao")] string? Observacao,
    [property: JsonPropertyName("anterior")] decimal? Anterior,
    [property: JsonPropertyName("mes_anterior")] string? MesAnterior);
