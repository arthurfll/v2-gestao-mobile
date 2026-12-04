using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record DadosDaContaDto(
    [property: JsonPropertyName("empresa")] string Empresa,
    [property: JsonPropertyName("banco")] string Banco,
    [property: JsonPropertyName("descricao")] string Descricao,
    [property: JsonPropertyName("gerente")] string? Gerente,
    [property: JsonPropertyName("ativa")] bool Ativa);
