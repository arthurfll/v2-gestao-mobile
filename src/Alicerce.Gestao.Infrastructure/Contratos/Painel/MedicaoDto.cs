using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

internal sealed record MedicaoDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("obra")] int Obra,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("comp")] string Comp,
    [property: JsonPropertyName("bruto")] decimal Bruto,
    [property: JsonPropertyName("ret")] decimal Ret,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("prot")] bool Prot,
    [property: JsonPropertyName("processo")] string? Processo,
    [property: JsonPropertyName("protocolo")] string? Protocolo,
    [property: JsonPropertyName("unidade")] string? Unidade,
    [property: JsonPropertyName("situacao")] string? Situacao,
    [property: JsonPropertyName("tramitou")] string? Tramitou,
    [property: JsonPropertyName("entrega")] string? Entrega,
    [property: JsonPropertyName("paga")] bool Paga,
    [property: JsonPropertyName("rec_erp")] decimal? RecErp,
    [property: JsonPropertyName("pendente")] decimal? Pendente);
