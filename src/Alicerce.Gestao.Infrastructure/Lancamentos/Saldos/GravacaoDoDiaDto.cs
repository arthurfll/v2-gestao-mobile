using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record GravacaoDoDiaDto(
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("linhas")] List<LinhaDeSaldoDto> Linhas,
    [property: JsonPropertyName("ajustes")] List<AjusteDto> Ajustes);
