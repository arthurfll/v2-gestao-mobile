using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FluxoDeCaixa;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(FluxoDto))]
internal sealed partial class JsonDoFluxo : JsonSerializerContext;
