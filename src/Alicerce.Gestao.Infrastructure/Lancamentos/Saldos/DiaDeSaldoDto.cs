using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

/// <summary>GET /api/saldo (backend/app/rotas/saldo.py).</summary>
internal sealed record DiaDeSaldoDto(
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("lancado")] bool Lancado,
    [property: JsonPropertyName("salvo_por")] string? SalvoPor,
    [property: JsonPropertyName("salvo_em")] string? SalvoEm,
    [property: JsonPropertyName("data_anterior")] string? DataAnterior,
    [property: JsonPropertyName("contas")] List<ContaDoDiaDto> Contas,
    [property: JsonPropertyName("ajustes")] List<AjusteDto> Ajustes,
    [property: JsonPropertyName("dias_lancados")] List<string> DiasLancados,
    [property: JsonPropertyName("pode_editar")] bool PodeEditar);
