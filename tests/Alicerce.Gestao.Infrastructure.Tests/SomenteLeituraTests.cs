using System.Net;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;
using Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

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

    [Theory]
    [InlineData("PUT", "/api/saldo", false)]
    [InlineData("PUT", "/api/estoque", false)]
    [InlineData("POST", "/api/atualizacao", false)]
    [InlineData("GET", "/api/estoque?mes=2026-12", true)]
    [InlineData("POST", "/api/auth/entrar", true)]
    [InlineData("POST", "/api/auth/senha", true)]
    [InlineData("POST", "/api/auth/sair", true)]
    public async Task App_somente_leitura_so_envia_o_que_e_do_acesso(string metodo, string caminho, bool chega)
    {
        var opcoes = new OpcoesDaApi(new Uri("https://gestao.exemplo.com"), "teste", false, somenteLeitura: true);
        var servidor = new Contador();
        using var http = new HttpClient(new SomenteLeituraHandler(opcoes) { InnerHandler = servidor })
        {
            BaseAddress = opcoes.Endereco,
        };

        await http.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), caminho));

        Assert.Equal(chega ? 1 : 0, servidor.Idas);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Somente_leitura_nao_oferece_atualizar_o_erp(bool somenteLeitura, bool pode)
    {
        var api = new ApiFalsa(somenteLeitura).Responder("""{"dados_em":null,"pode":true,"ultima":null}""");

        var estado = await new AtualizacaoDoErpApi(api.Cliente).ObterEstadoAsync(default);

        Assert.Equal(pode, estado.Valor.Pode);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Somente_leitura_nao_oferece_editar_o_estoque(bool somenteLeitura, bool pode)
    {
        var api = new ApiFalsa(somenteLeitura).Responder(
            """{"mes":"2026-12","obras":[],"lancado":false,"salvo_por":null,"salvo_em":null,"meses_lancados":[],"pode_editar":true}""");

        var mes = await new EstoqueApi(api.Cliente).ObterAsync(new DateOnly(2026, 12, 1), default);

        Assert.Equal(pode, mes.Valor.PodeEditar);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Somente_leitura_nao_oferece_editar_o_saldo(bool somenteLeitura, bool pode)
    {
        var api = new ApiFalsa(somenteLeitura).Responder(
            """{"data":"2026-12-04","lancado":false,"salvo_por":null,"salvo_em":null,"data_anterior":null,"contas":[],"ajustes":[],"dias_lancados":[],"pode_editar":true}""");

        var dia = await new SaldoApi(api.Cliente, TimeProvider.System).ObterDiaAsync(new DateOnly(2026, 12, 4), default);

        Assert.Equal(pode, dia.Valor.PodeEditar);
    }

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
