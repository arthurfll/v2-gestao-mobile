using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(DiaDeSaldoDto))]
[JsonSerializable(typeof(List<EventoDeSaldoDto>))]
[JsonSerializable(typeof(GravacaoDoDiaDto))]
[JsonSerializable(typeof(GravacaoFeitaDto))]
[JsonSerializable(typeof(List<ContaBancariaDto>))]
[JsonSerializable(typeof(DadosDaContaDto))]
[JsonSerializable(typeof(ContaCriadaDto))]
[JsonSerializable(typeof(ContaEditadaDto))]
internal sealed partial class JsonDoSaldo : JsonSerializerContext;
