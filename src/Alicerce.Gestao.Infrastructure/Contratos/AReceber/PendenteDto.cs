using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record PendenteDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("competencia")] string Competencia,
    [property: JsonPropertyName("bruto")] decimal Bruto,
    [property: JsonPropertyName("v")] decimal AReceber,
    [property: JsonPropertyName("recebido")] decimal Recebido,
    [property: JsonPropertyName("ultimo_recebimento")] string? UltimoRecebimento,
    [property: JsonPropertyName("id_status")] int IdStatus,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("protocolada")] bool Protocolada,
    [property: JsonPropertyName("processo")] string? Processo,
    [property: JsonPropertyName("protocolo")] string? Protocolo,
    [property: JsonPropertyName("unidade")] string? Unidade,
    [property: JsonPropertyName("situacao")] string? Situacao,
    [property: JsonPropertyName("tramitou")] string? Tramitou,
    [property: JsonPropertyName("entrega")] string? Entrega,
    [property: JsonPropertyName("orgao")] string Orgao,
    [property: JsonPropertyName("mudou")] UltimaMudancaDto? Mudou);
