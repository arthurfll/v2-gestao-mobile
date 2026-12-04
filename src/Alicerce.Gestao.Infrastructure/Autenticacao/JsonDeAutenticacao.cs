using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Autenticacao;

[JsonSourceGenerationOptions(
    JsonSerializerDefaults.Web, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(EstadoLoginDto))]
[JsonSerializable(typeof(EntradaDto))]
[JsonSerializable(typeof(TrocaSenhaDto))]
[JsonSerializable(typeof(SaidaDto))]
[JsonSerializable(typeof(CorpoVazioDto))]
internal sealed partial class JsonDeAutenticacao : JsonSerializerContext;
