using System.Net;
using System.Text.Json;
using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Infrastructure.Api;

internal static class TradutorDeErros
{
    public static Falha Traduzir(HttpStatusCode status, string corpo)
    {
        var tipo = (int)status switch
        {
            401 => TipoDeFalha.NaoAutenticado,
            403 => TipoDeFalha.SemPermissao,
            409 => TipoDeFalha.Conflito,
            400 or 422 => TipoDeFalha.DadosInvalidos,
            423 => TipoDeFalha.Bloqueado,
            429 => TipoDeFalha.MuitasTentativas,
            _ => TipoDeFalha.Servidor,
        };

        var padrao = tipo == TipoDeFalha.MuitasTentativas
            ? "Muitas tentativas. Aguarde um minuto."
            : $"Erro {(int)status}";
        return new Falha(tipo, Detalhe(corpo) ?? padrao);
    }

    /// <summary><c>detail</c> pode ser um texto ou a lista de validação.</summary>
    private static string? Detalhe(string corpo)
    {
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            if (documento.RootElement.ValueKind != JsonValueKind.Object
                || !documento.RootElement.TryGetProperty("detail", out var detalhe))
            {
                return null;
            }

            return detalhe.ValueKind switch
            {
                JsonValueKind.String => detalhe.GetString(),
                JsonValueKind.Array => "Dados inválidos: " + string.Join("; ", detalhe.EnumerateArray()
                    .Select(item => item.TryGetProperty("msg", out var msg) ? msg.GetString() : null)
                    .Where(msg => msg is not null)),
                _ => null,
            };
        }
        catch (JsonException)
        {
            // Resposta sem JSON (por exemplo, página de erro do Nginx).
            return null;
        }
    }
}
