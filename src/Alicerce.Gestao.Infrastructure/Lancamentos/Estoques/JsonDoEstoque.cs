using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(MesDeEstoqueDto))]
[JsonSerializable(typeof(GravacaoDeEstoqueDto))]
[JsonSerializable(typeof(EstoqueGravadoDto))]
internal sealed partial class JsonDoEstoque : JsonSerializerContext;
