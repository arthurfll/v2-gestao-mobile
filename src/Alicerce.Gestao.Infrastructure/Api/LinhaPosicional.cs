using System.Text.Json;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Algumas rotas mandam linhas como arrays: o tamanho é conferido antes de ler qualquer posição.</summary>
internal readonly struct LinhaPosicional
{
    private readonly JsonElement _linha;

    public LinhaPosicional(JsonElement linha, int colunas)
    {
        if (linha.ValueKind != JsonValueKind.Array || linha.GetArrayLength() != colunas)
        {
            throw new FormatException($"Linha fora do formato: esperadas {colunas} colunas.");
        }

        _linha = linha;
    }

    public string Texto(int i) => _linha[i].GetString() ?? throw new FormatException($"Texto ausente na coluna {i}.");

    public decimal Valor(int i) => _linha[i].GetDecimal();

    public int Inteiro(int i) => _linha[i].GetInt32();

    public DateOnly Dia(int i) => DataDaApi.Dia(Texto(i));

    public DateOnly Mes(int i) => DataDaApi.Mes(Texto(i));
}
