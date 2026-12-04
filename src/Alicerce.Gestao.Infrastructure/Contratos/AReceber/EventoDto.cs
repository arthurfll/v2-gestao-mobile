using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record EventoDto(
    [property: JsonPropertyName("quando")] string Quando,
    [property: JsonPropertyName("id")] int Medicao,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("autor")] string Autor,
    [property: JsonPropertyName("mudancas")] List<MudancaDto> Mudancas);
