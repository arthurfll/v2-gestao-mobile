using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record SemanaRealizadaDto(
    [property: JsonPropertyName("inicio")] string Inicio,
    [property: JsonPropertyName("entradas")] decimal Entradas,
    [property: JsonPropertyName("saidas")] decimal Saidas);
