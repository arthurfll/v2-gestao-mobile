using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record ContaNaTesourariaDto(
    [property: JsonPropertyName("Empresa")] string Empresa,
    [property: JsonPropertyName("Banco")] string Banco,
    [property: JsonPropertyName("Descricao")] string Descricao,
    [property: JsonPropertyName("LimiteTotal")] decimal LimiteTotal,
    [property: JsonPropertyName("LimiteUtilizado")] decimal LimiteUtilizado,
    [property: JsonPropertyName("AplicadoLivre")] decimal AplicadoLivre,
    [property: JsonPropertyName("AplicadoBloqueado")] decimal AplicadoBloqueado,
    [property: JsonPropertyName("SaldoEmConta")] decimal SaldoEmConta,
    [property: JsonPropertyName("Data")] string Data);
