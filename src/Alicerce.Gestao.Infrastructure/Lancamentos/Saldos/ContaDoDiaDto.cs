using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record ContaDoDiaDto(
    [property: JsonPropertyName("conta_id")] int ContaId,
    [property: JsonPropertyName("empresa")] string Empresa,
    [property: JsonPropertyName("banco")] string Banco,
    [property: JsonPropertyName("descricao")] string Descricao,
    [property: JsonPropertyName("gerente")] string? Gerente,
    [property: JsonPropertyName("valores")] ValoresDeSaldoDto? Valores,
    [property: JsonPropertyName("anterior")] ValoresDeSaldoDto? Anterior);
