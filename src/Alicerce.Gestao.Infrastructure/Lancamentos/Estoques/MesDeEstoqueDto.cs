using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

/// <summary>GET /api/estoque (backend/app/rotas/estoque.py).</summary>
internal sealed record MesDeEstoqueDto(
    [property: JsonPropertyName("mes")] string Mes,
    [property: JsonPropertyName("obras")] List<ObraNoEstoqueDto> Obras,
    [property: JsonPropertyName("lancado")] bool Lancado,
    [property: JsonPropertyName("salvo_por")] string? SalvoPor,
    [property: JsonPropertyName("salvo_em")] string? SalvoEm,
    [property: JsonPropertyName("meses_lancados")] List<string> MesesLancados,
    [property: JsonPropertyName("pode_editar")] bool PodeEditar);
