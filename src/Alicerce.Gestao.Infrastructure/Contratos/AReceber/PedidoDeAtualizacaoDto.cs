using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record PedidoDeAtualizacaoDto(
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("pedido_em")] string PedidoEm,
    [property: JsonPropertyName("concluido_em")] string? ConcluidoEm,
    [property: JsonPropertyName("mensagem")] string? Mensagem,
    [property: JsonPropertyName("por")] string Por);
