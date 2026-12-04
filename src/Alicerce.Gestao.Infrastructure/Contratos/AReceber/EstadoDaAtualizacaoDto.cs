using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

/// <summary>GET e POST /api/atualizacao (backend/app/rotas/atualizacao.py).</summary>
internal sealed record EstadoDaAtualizacaoDto(
    [property: JsonPropertyName("dados_em")] string? DadosEm,
    [property: JsonPropertyName("pode")] bool Pode,
    [property: JsonPropertyName("ultima")] PedidoDeAtualizacaoDto? Ultima);
