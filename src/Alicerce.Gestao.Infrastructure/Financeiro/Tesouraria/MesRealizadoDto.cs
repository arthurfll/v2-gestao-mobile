using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record MesRealizadoDto(
    [property: JsonPropertyName("mes")] string Mes,
    [property: JsonPropertyName("entradas")] decimal Entradas,
    [property: JsonPropertyName("saidas")] decimal Saidas);
