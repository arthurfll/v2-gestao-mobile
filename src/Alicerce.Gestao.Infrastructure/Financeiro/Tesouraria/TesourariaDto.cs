using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

/// <summary>GET /api/tesouraria (backend/app/rotas/tesouraria.py).</summary>
internal sealed record TesourariaDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("contas")] List<ContaNaTesourariaDto> Contas,
    [property: JsonPropertyName("estoque")] List<EstoqueNaObraDto> Estoque,
    [property: JsonPropertyName("receber")] List<ItemAReceberDto> Receber,
    [property: JsonPropertyName("vencidos")] List<VencidoDto> Vencidos,
    [property: JsonPropertyName("pagar_semanas")] List<SemanaAPagarDto> PagarSemanas,
    [property: JsonPropertyName("pagar_grupos")] List<JsonElement> PagarGrupos,
    [property: JsonPropertyName("realizado")] List<MesRealizadoDto> Realizado,
    [property: JsonPropertyName("realizado_semanas")] List<SemanaRealizadaDto> RealizadoSemanas,
    [property: JsonPropertyName("titulos")] List<JsonElement> Titulos,
    [property: JsonPropertyName("saidas_meses")] List<JsonElement> SaidasMeses,
    [property: JsonPropertyName("medido")] List<JsonElement> Medido,
    [property: JsonPropertyName("curva_receb")] List<JsonElement> CurvaReceb,
    [property: JsonPropertyName("gasto_obras")] List<JsonElement> GastoObras,
    [property: JsonPropertyName("medido_obras")] List<JsonElement> MedidoObras,
    [property: JsonPropertyName("centro_contrato")] Dictionary<string, string> CentroContrato,
    [property: JsonPropertyName("centros_excluidos")] List<string> CentrosExcluidos,
    [property: JsonPropertyName("erp_atualizado")] string? ErpAtualizado);
