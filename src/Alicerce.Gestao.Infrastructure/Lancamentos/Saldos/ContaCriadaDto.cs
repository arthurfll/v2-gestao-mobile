using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record ContaCriadaDto(
    [property: JsonPropertyName("conta_id")] int ContaId);
