using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Inicio;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(NumerosDoInicioDto))]
internal sealed partial class JsonDoInicio : JsonSerializerContext;
