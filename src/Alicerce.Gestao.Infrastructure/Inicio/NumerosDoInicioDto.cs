using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Inicio;

/// <summary>GET /api/painel/inicio. Os campos de Compras só vêm para quem vê Compras.</summary>
internal sealed record NumerosDoInicioDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("compras_atrasados")] string? ComprasAtrasados = null,
    [property: JsonPropertyName("compras_total_ano")] decimal? ComprasTotalAno = null,
    [property: JsonPropertyName("compras_erro")] bool? ComprasErro = null);
