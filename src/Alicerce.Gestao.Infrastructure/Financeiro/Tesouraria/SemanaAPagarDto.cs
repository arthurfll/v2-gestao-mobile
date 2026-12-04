using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record SemanaAPagarDto(
    [property: JsonPropertyName("adiavel")] decimal Adiavel,
    [property: JsonPropertyName("nao_adiavel")] decimal NaoAdiavel);
