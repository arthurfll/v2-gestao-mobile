using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record LinhaDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("competencia")] string? Competencia,
    [property: JsonPropertyName("bruto")] decimal Bruto,
    [property: JsonPropertyName("retencao")] decimal? Retencao,
    [property: JsonPropertyName("recebido")] decimal Recebido,
    [property: JsonPropertyName("saldo")] decimal Saldo,
    [property: JsonPropertyName("status")] string? Status,
    [property: JsonPropertyName("processo")] string? Processo,
    [property: JsonPropertyName("protocolo")] string? Protocolo,
    [property: JsonPropertyName("unidade")] string? Unidade,
    [property: JsonPropertyName("situacao")] string? Situacao,
    [property: JsonPropertyName("etapa")] string? Etapa,
    [property: JsonPropertyName("parado60")] bool Parado,
    [property: JsonPropertyName("alerta30")] bool Alerta,
    [property: JsonPropertyName("idade_txt")] string? Idade,
    [property: JsonPropertyName("notas")] List<NotaDto> Notas);
