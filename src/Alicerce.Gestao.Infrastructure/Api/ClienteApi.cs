using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Envia requisições e traduz respostas e erros. Nunca repete uma chamada por conta própria.</summary>
public sealed class ClienteApi(HttpClient http, CacheDeConsultas cache, OpcoesDaApi opcoes)
{
    /// <summary>Os adaptadores usam para não oferecer edição que o app não vai enviar.</summary>
    public bool SomenteLeitura => opcoes.SomenteLeitura;

    public Task<Resultado<T>> ObterAsync<T>(string caminho, JsonTypeInfo<T> tipo, CancellationToken cancelamento) =>
        EnviarAsync(new HttpRequestMessage(HttpMethod.Get, caminho), caminho, tipo, cancelamento);

    /// <summary>
    /// Leitura de negócio: passa pela memória da sessão (chamadas iguais vão uma vez só ao servidor, falha não é
    /// guardada, resposta antiga é descartada) e mapeia fora da thread de UI. /api/auth fica em
    /// <see cref="ObterAsync{T}"/>.
    /// </summary>
    /// <param name="caminho">Completo, com a query: é a chave da memória.</param>
    public async Task<Resultado<T>> LerAsync<TDto, T>(
        string caminho, JsonTypeInfo<TDto> tipo, Func<TDto, T> mapear, CancellationToken cancelamento)
        where TDto : class
    {
        // A ida é compartilhada: não leva o cancelamento de quem chamou (o limite é o tempo do HttpClient).
        async Task<TDto> OrigemAsync()
        {
            var resposta = await ObterAsync(caminho, tipo, CancellationToken.None);
            return resposta.Sucesso ? resposta.Valor : throw new LeituraRecusadaException(resposta.Falha!);
        }

        TDto dto;
        try
        {
            try
            {
                dto = await cache.BuscarAsync(caminho, OrigemAsync, cancelamento);
            }
            catch (RespostaAntigaException e) when (!e.SessaoTrocada)
            {
                // Uma escrita invalidou a consulta durante o voo: sem outra ida, a tela ficaria sem o dado.
                dto = await cache.BuscarAsync(caminho, OrigemAsync, cancelamento);
            }
        }
        catch (LeituraRecusadaException e)
        {
            return Resultado<T>.Erro(e.Falha);
        }

        try
        {
            return Resultado<T>.Ok(await Task.Run(() => mapear(dto), cancelamento));
        }
        catch (Exception e) when (e is FormatException or JsonException or InvalidOperationException or ArgumentException
            or KeyNotFoundException or IndexOutOfRangeException or NullReferenceException or OverflowException)
        {
            // Formato diferente do esperado nunca vira número errado nem exceção solta na tela.
            return RespostaInvalida<T>();
        }
    }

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
