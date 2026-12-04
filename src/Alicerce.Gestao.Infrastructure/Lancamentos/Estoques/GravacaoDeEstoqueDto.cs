using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

internal sealed record GravacaoDeEstoqueDto(
    [property: JsonPropertyName("mes")] string Mes,
    [property: JsonPropertyName("linhas")] List<LinhaDeEstoqueDto> Linhas);
