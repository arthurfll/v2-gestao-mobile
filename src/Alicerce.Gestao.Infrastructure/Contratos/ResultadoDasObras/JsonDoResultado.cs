using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.ResultadoDasObras;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(ResultadoDto))]
internal sealed partial class JsonDoResultado : JsonSerializerContext;
