using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

/// <summary>GET /api/contaspagar (backend/app/rotas/contaspagar.py).</summary>
internal sealed record ContasAPagarDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("t")] List<TituloDto> T,
    [property: JsonPropertyName("div_paga")] List<DividaPagaDto> DivPaga,
    [property: JsonPropertyName("creditos")] List<CreditoDto> Creditos,
    [property: JsonPropertyName("limites")] List<LimiteBancarioDto> Limites,
    [property: JsonPropertyName("caixa")] CaixaDisponivelDto Caixa,
    [property: JsonPropertyName("recebido_12m")] decimal Recebido12m,
    [property: JsonPropertyName("obras")] List<ObraAReceberDto> Obras,
    [property: JsonPropertyName("centros_excluidos")] List<string> CentrosExcluidos);
