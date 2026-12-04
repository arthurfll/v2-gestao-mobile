using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record ResumoDaListaDto(
    [property: JsonPropertyName("qtd")] int Quantidade,
    [property: JsonPropertyName("saldo")] decimal Saldo,
    [property: JsonPropertyName("bruto")] decimal Bruto,
    [property: JsonPropertyName("retencao_informada")] decimal RetencaoInformada,
    [property: JsonPropertyName("qtd_retencao_nao_informada")] int SemRetencaoInformada,
    [property: JsonPropertyName("recebido")] decimal Recebido);
