using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

internal sealed record GravacaoFeitaDto(
    [property: JsonPropertyName("novas")] int Novas,
    [property: JsonPropertyName("alteradas")] int Alteradas);
