using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(AcompanhamentoDto))]
[JsonSerializable(typeof(List<NotaFiscalDto>))]
[JsonSerializable(typeof(List<RecebimentoNoErpDto>))]
[JsonSerializable(typeof(EstadoDaAtualizacaoDto))]
[JsonSerializable(typeof(PedidoVazioDto))]
internal sealed partial class JsonDoAcompanhamento : JsonSerializerContext;
