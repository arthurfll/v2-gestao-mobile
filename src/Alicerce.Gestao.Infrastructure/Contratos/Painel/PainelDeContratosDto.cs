using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

/// <summary>GET /api/painel/contratos (backend/app/rotas/painel_contratos.py).</summary>
internal sealed record PainelDeContratosDto(
    [property: JsonPropertyName("hoje")] string Hoje,
    [property: JsonPropertyName("contratos")] List<ContratoDto> Contratos,
    [property: JsonPropertyName("cidades")] List<CidadeDto> Cidades,
    [property: JsonPropertyName("obras")] List<ObraDto> Obras,
    [property: JsonPropertyName("medicoes")] List<MedicaoDto> Medicoes,
    [property: JsonPropertyName("recebimentos")] List<RecebimentoDto> Recebimentos,
    [property: JsonPropertyName("centros")] List<CentroDoContratoDto> Centros,
    [property: JsonPropertyName("obra_centro")] List<CentroDaObraDto> ObraCentro);
