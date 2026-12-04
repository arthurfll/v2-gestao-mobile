using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record GrupoDto(
    [property: JsonPropertyName("chave")] string Chave,
    [property: JsonPropertyName("rotulo")] string Rotulo,
    [property: JsonPropertyName("nup")] string? Nup,
    [property: JsonPropertyName("subtotal_recorte")] decimal Subtotal,
    [property: JsonPropertyName("saldo_nup")] decimal? SaldoDoNup,
    [property: JsonPropertyName("bms_nup")] List<BmDoNupDto>? BmsDoNup,
    [property: JsonPropertyName("linhas")] List<LinhaDto> Linhas);
