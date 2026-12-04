using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record OpcoesDto(
    [property: JsonPropertyName("contratos")] List<ContratoDoFiltroDto> Contratos,
    [property: JsonPropertyName("obras")] List<ObraDoFiltroDto> Obras,
    [property: JsonPropertyName("competencias")] List<string> Competencias);
