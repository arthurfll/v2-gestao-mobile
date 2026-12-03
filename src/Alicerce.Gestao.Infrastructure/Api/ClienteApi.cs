using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Envia requisições e traduz respostas e erros. Nunca repete uma chamada por conta própria.</summary>
public sealed class ClienteApi(HttpClient http, CacheDeConsultas cache)
{
    public Task<Resultado<T>> ObterAsync<T>(string caminho, JsonTypeInfo<T> tipo, CancellationToken cancelamento) =>
        EnviarAsync(new HttpRequestMessage(HttpMethod.Get, caminho), caminho, tipo, cancelamento);

    public Task<Resultado<T>> EscreverAsync<TCorpo, T>(
        HttpMethod metodo, string caminho, TCorpo corpo, JsonTypeInfo<TCorpo> tipoDoCorpo, JsonTypeInfo<T> tipo,
        CancellationToken cancelamento)
    {
        var requisicao = new HttpRequestMessage(metodo, caminho)
        {
            Content = new StringContent(JsonSerializer.Serialize(corpo, tipoDoCorpo), Encoding.UTF8, "application/json"),
        };
        return EnviarAsync(requisicao, caminho, tipo, cancelamento);
    }

    private async Task<Resultado<T>> EnviarAsync<T>(
        HttpRequestMessage requisicao, string caminho, JsonTypeInfo<T> tipo, CancellationToken cancelamento)
    {
        using (requisicao)
        {
            try
            {
                using var resposta = await http.SendAsync(requisicao, cancelamento);
                if (!resposta.IsSuccessStatusCode)
                {
                    var corpo = await resposta.Content.ReadAsStringAsync(cancelamento);
                    return Resultado<T>.Erro(TradutorDeErros.Traduzir(resposta.StatusCode, corpo));
                }

                if (requisicao.Method != HttpMethod.Get)
                {
                    cache.AposEscrita(caminho);
                }

                await using var fluxo = await resposta.Content.ReadAsStreamAsync(cancelamento);
                // Fora da thread de UI: algumas respostas são grandes.
                var valor = await Task.Run(
                    async () => await JsonSerializer.DeserializeAsync(fluxo, tipo, cancelamento), cancelamento);
                return valor is null ? RespostaInvalida<T>() : Resultado<T>.Ok(valor);
            }
            catch (HttpRequestException)
            {
                return Resultado<T>.Erro(TipoDeFalha.SemConexao, "Falha de conexão. Tente de novo.");
            }
            catch (OperationCanceledException) when (!cancelamento.IsCancellationRequested)
            {
                return Resultado<T>.Erro(TipoDeFalha.SemConexao, "O servidor demorou a responder. Tente de novo.");
            }
            catch (JsonException)
            {
                return RespostaInvalida<T>();
            }
        }
    }

    private static Resultado<T> RespostaInvalida<T>() =>
        Resultado<T>.Erro(TipoDeFalha.Servidor, "O servidor devolveu uma resposta inesperada.");
}
