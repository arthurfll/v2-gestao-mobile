using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FolhaDePagamento;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(FolhaDto))]
internal sealed partial class JsonDaFolha : JsonSerializerContext;
