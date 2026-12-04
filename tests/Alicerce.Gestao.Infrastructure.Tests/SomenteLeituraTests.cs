using System.Net;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Tests;

public class SomenteLeituraTests
{
    [Theory]
    [InlineData("https://gestao.exemplo.com", "PUT", "/api/saldo", false)]
    [InlineData("https://gestao.exemplo.com", "POST", "/api/saldo/contas", false)]
    [InlineData("https://gestao.exemplo.com", "POST", "/api/auth/senha", false)]
    [InlineData("https://gestao.exemplo.com", "GET", "/api/saldo?data=2026-12-04", true)]
    [InlineData("https://gestao.exemplo.com", "POST", "/api/auth/entrar", true)]
    [InlineData("https://gestao.exemplo.com", "POST", "/api/auth/sair", true)]
    [InlineData("http://localhost:8080", "PUT", "/api/saldo", true)]
    public async Task Build_de_teste_so_escreve_na_maquina_de_desenvolvimento(
        string endereco, string metodo, string caminho, bool chega)
    {
        var opcoes = new OpcoesDaApi(new Uri(endereco), "teste", permitirHttpLocal: true, testeEmDebug: true);
        var servidor = new Contador();
        using var http = new HttpClient(new SomenteLeituraHandler(opcoes) { InnerHandler = servidor })
        {
            BaseAddress = opcoes.Endereco,
        };

        await http.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), caminho));

        Assert.Equal(chega ? 1 : 0, servidor.Idas);
    }

    [Fact]
    public void Build_publicado_grava_normalmente() =>
        Assert.False(new OpcoesDaApi(new Uri("https://gestao.exemplo.com"), "teste", false).SomenteLeitura);

    private sealed class Contador : HttpMessageHandler
    {
        public int Idas { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Idas++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
