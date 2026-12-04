using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

/// <summary>GET /api/acompanhamento (backend/app/rotas/acompanhamento.py).</summary>
internal sealed record AcompanhamentoDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("receber")] List<PendenteDto> Receber,
    [property: JsonPropertyName("contratos")] List<ContratoDoAcompanhamentoDto> Contratos,
    [property: JsonPropertyName("mensal")] List<MesDto> Mensal,
    [property: JsonPropertyName("recebimentos")] List<RecebimentoRecenteDto> Recebimentos,
    [property: JsonPropertyName("erp_lido_em")] string? ErpLidoEm,
    [property: JsonPropertyName("eventos")] List<EventoDto> Eventos,
    [property: JsonPropertyName("robo_visto_em")] string? RoboVistoEm,
    [property: JsonPropertyName("reaj_pagos")] int ReajustesPagos,
    [property: JsonPropertyName("reaj_pagos_lista")] List<ReajustePagoDto> ListaDePagos);
