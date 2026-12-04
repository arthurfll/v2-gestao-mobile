using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record ContaEditadaDto(
    [property: JsonPropertyName("alterada")] bool Alterada);
