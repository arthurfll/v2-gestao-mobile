using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

/// <summary><c>observacao</c> vai sempre: aqui, ao contrário do saldo, ausente apaga.</summary>
internal sealed record LinhaDeEstoqueDto(
    [property: JsonPropertyName("obra_id")] int ObraId,
    [property: JsonPropertyName("valor")] decimal Valor,
    [property: JsonPropertyName("observacao")] string? Observacao);
