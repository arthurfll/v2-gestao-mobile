using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record VencidoDto(
    [property: JsonPropertyName("fonte")] string Fonte,
    [property: JsonPropertyName("idade")] string Idade,
    [property: JsonPropertyName("nao_adiavel")] bool NaoAdiavel,
    [property: JsonPropertyName("v")] decimal V);
