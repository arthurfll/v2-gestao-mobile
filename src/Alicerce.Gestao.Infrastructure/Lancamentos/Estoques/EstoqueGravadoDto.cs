using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

internal sealed record EstoqueGravadoDto(
    [property: JsonPropertyName("novas")] int Novas,
    [property: JsonPropertyName("alteradas")] int Alteradas);
