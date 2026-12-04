using System.Net;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Contratos.AReceber;

namespace Alicerce.Gestao.Infrastructure.Tests;

public sealed class AcompanhamentoApiTests
{
    private readonly ApiFalsa _api = new();

    [Fact]
    public async Task Documentos_da_medicao_leem_as_rotas_por_id()
    {
        _api.Responder("""[{"numero":"1","regra":"VALOR","data":"2026-10-02","valor":10.5,"liquido":10,"aberto":0,"texto":null,"empenho":null}]""")
            .Responder("[]");
        var leitor = new AcompanhamentoApi(_api.Cliente);

        var notas = (await leitor.NotasAsync(7, default)).Valor;
        var recebimentos = (await leitor.RecebimentosAsync(7, default)).Valor;

        Assert.Equal(["GET /api/acompanhamento/notas/7", "GET /api/acompanhamento/recebimentos/7"], _api.Pedidos);
        Assert.Equal(10.5m, Assert.Single(notas).Valor);
        Assert.Empty(recebimentos);
    }

    [Fact]
    public async Task Resposta_sem_campo_esperado_e_falha_e_nao_zero()
    {
        _api.Responder("""{"hoje":"2026-12-03"}""");

        var resposta = await new AcompanhamentoApi(_api.Cliente).ObterAsync(default);

        Assert.Equal(TipoDeFalha.Servidor, resposta.Falha?.Tipo);
    }

    [Fact]
    public async Task Pedido_de_releitura_envia_corpo_vazio_e_le_o_estado()
    {
        _api.Responder("""
            {"dados_em":"2026-12-03T09:00:00.123456Z","pode":true,
             "ultima":{"status":"PEDIDA","pedido_em":"2026-12-03T12:00:00Z","iniciado_em":null,"concluido_em":null,"mensagem":null,"por":"Pessoa"}}
            """);

        var estado = (await new AtualizacaoDoErpApi(_api.Cliente).PedirAsync(default)).Valor;

        Assert.Equal(["POST /api/atualizacao"], _api.Pedidos);
        Assert.Equal("{}", Assert.Single(_api.Corpos));
        Assert.True(estado.Ultima!.EmAndamento);
        Assert.Equal(SituacaoDoPedido.Pedida, estado.Ultima.Situacao);
    }

    [Fact]
    public async Task Recusa_do_servidor_chega_com_a_mensagem()
    {
        _api.Responder("""{"detail":"Só o administrador pode pedir a atualização."}""", HttpStatusCode.Forbidden);

        var resposta = await new AtualizacaoDoErpApi(_api.Cliente).PedirAsync(default);

        Assert.Equal("Só o administrador pode pedir a atualização.", resposta.Falha?.Mensagem);
    }
}
