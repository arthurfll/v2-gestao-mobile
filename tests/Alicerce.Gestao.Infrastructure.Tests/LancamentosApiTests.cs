using System.Net;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;
using Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

namespace Alicerce.Gestao.Infrastructure.Tests;

/// <summary>Saldo bancário e estoque: rota, corpo e mapeamento, com JSON sintético.</summary>
public class LancamentosApiTests
{
    private const string Dia = """
        {"data":"2026-12-03","lancado":true,"salvo_por":"Pessoa","salvo_em":"2026-12-03T12:30:00.123000Z",
         "data_anterior":null,
         "contas":[
          {"conta_id":1,"empresa":"Alicerce","banco":"Banco Teste","descricao":"Movimento","gerente":null,
           "valores":{"lce":100.0,"lcg":0.0,"uce":10.5,"ucg":0.0,"apb":0.0,"apl":0.0,"sc":-1234.56},"observacao":"x","anterior":null},
          {"conta_id":2,"empresa":"V2 Engenharia","banco":"Banco Dois","descricao":"Garantida","gerente":"G",
           "valores":null,"observacao":null,"anterior":null}],
         "ajustes":[{"id":7,"descricao":"Ajuste","valor":-5.1}],"dias_lancados":["2026-12-03","2026-12-02"],"pode_editar":true}
        """;

    private readonly ApiFalsa _api = new();

    // 01:00 UTC do dia 4 ainda é dia 3 em Fortaleza.
    private SaldoApi Saldo => new(_api.Cliente, new RelogioFixo(new(2026, 12, 4, 1, 0, 0, TimeSpan.Zero)));

    [Fact]
    public async Task Saldo_sem_data_pede_o_hoje_de_fortaleza_e_mapeia()
    {
        _api.Responder(Dia);

        var dia = (await Saldo.ObterDiaAsync(null, default)).Valor;

        Assert.Equal(["GET /api/saldo?data=2026-12-03"], _api.Pedidos);
        Assert.Equal(-1234.56m, dia.Contas[0].Valores!.SaldoEmConta);
        // Não lançado continua nulo: é diferente de zero.
        Assert.Null(dia.Contas[1].Valores);
        Assert.Null(dia.DataAnterior);
        Assert.Equal(new DateTimeOffset(2026, 12, 3, 12, 30, 0, 123, TimeSpan.Zero), dia.SalvoEm);
        Assert.Equal(new AjusteDoDia(7, "Ajuste", -5.1m), Assert.Single(dia.Ajustes));
    }

    [Fact]
    public async Task Salvar_saldo_omite_a_observacao_e_invalida_o_dia()
    {
        _api.Responder(Dia).Responder("""{"ok":true,"novas":1,"alteradas":2}""").Responder(Dia);
        await Saldo.ObterDiaAsync(new(2026, 12, 3), default);

        var gravacao = new GravacaoDoDia(
            new(2026, 12, 3), [new(1, new ValoresDeSaldo(SaldoEmConta: 10.25m))], [new(null, "Novo", 3m)]);
        var resposta = await Saldo.SalvarDiaAsync(gravacao, default);

        Assert.Equal(new ResultadoDaGravacao(1, 2), resposta.Valor);
        Assert.Equal("PUT /api/saldo", _api.Pedidos[1]);
        Assert.Equal(
            """{"data":"2026-12-03","linhas":[{"conta_id":1,"lce":0,"lcg":0,"uce":0,"ucg":0,"apb":0,"apl":0,"sc":10.25}],"ajustes":[{"id":null,"descricao":"Novo","valor":3}]}""",
            _api.Corpos[1]);
        Assert.False(_api.Cache.TentarLer<object>("/api/saldo?data=2026-12-03", out _));
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, TipoDeFalha.DadosInvalidos)]
    [InlineData(HttpStatusCode.Forbidden, TipoDeFalha.SemPermissao)]
    [InlineData(HttpStatusCode.UnprocessableEntity, TipoDeFalha.DadosInvalidos)]
    public async Task Gravacao_recusada_mostra_a_mensagem_e_nao_repete(HttpStatusCode status, TipoDeFalha tipo)
    {
        _api.Responder("""{"detail":"Recusado."}""", status);

        var resposta = await Saldo.SalvarDiaAsync(new(new(2026, 12, 3), [], []), default);

        Assert.Equal(new Falha(tipo, "Recusado."), resposta.Falha);
        Assert.Single(_api.Pedidos);
    }

    [Fact]
    public async Task Historico_vem_como_array_na_raiz()
    {
        _api.Responder("""
            [{"quando":"2026-12-03T10:00:00Z","usuario":"Pessoa","data":"2026-12-02","conta":null,
              "campo":"lançou o dia (3 contas)","antes":null,"depois":null}]
            """);

        var evento = Assert.Single((await Saldo.ObterHistoricoAsync(default)).Valor);

        Assert.Equal(["GET /api/saldo/historico?dias=30"], _api.Pedidos);
        Assert.Null(evento.Antes);
        Assert.Equal(new DateOnly(2026, 12, 2), evento.Data);
    }

    [Fact]
    public async Task Criar_conta_rele_a_lista_para_devolver_a_conta()
    {
        _api.Responder("""{"ok":true,"conta_id":9}""").Responder("""
            [{"conta_id":9,"empresa":"Alicerce","banco":"Banco","descricao":"Nova","gerente":null,"ativa":true,"ultimo_saldo":null}]
            """);

        var conta = (await Saldo.CriarAsync(new("Alicerce", "Banco", "Nova", null), default)).Valor;

        Assert.Equal(["POST /api/saldo/contas", "GET /api/saldo/contas"], _api.Pedidos);
        Assert.Equal("""{"empresa":"Alicerce","banco":"Banco","descricao":"Nova","gerente":null,"ativa":true}""", _api.Corpos[0]);
        Assert.Equal(9, conta.Id);
    }

    [Fact]
    public async Task Conta_gravada_nao_vira_erro_se_a_releitura_falhar()
    {
        _api.Responder("""{"ok":true,"alterada":true}""").Responder("", HttpStatusCode.BadGateway);

        var resposta = await Saldo.EditarAsync(4, new("Alicerce", "Banco", "Editada", null, false), default);

        Assert.Equal("PUT /api/saldo/contas/4", _api.Pedidos[0]);
        Assert.Equal(4, resposta.Valor.Id);
    }

    [Fact]
    public async Task Conta_duplicada()
    {
        _api.Responder("""{"detail":"Já existe a conta."}""", HttpStatusCode.Conflict);

        var resposta = await Saldo.CriarAsync(new("Alicerce", "Banco", "Nova", null), default);

        Assert.Equal(new Falha(TipoDeFalha.Conflito, "Já existe a conta."), resposta.Falha);
    }

    [Fact]
    public async Task Estoque_mapeia_e_envia_sempre_a_observacao()
    {
        _api.Responder("""
            {"mes":"2026-11","obras":[{"obra_id":1,"obra":"Obra","contrato":"Contrato","ativa":true,"valor":null,
             "observacao":"nota","anterior":12.5,"mes_anterior":"2026-10"}],"lancado":false,"salvo_por":null,
             "salvo_em":null,"meses_lancados":["2026-10"],"pode_editar":true}
            """).Responder("""{"ok":true,"novas":1,"alteradas":0}""");
        var estoque = new EstoqueApi(_api.Cliente);

        var mes = (await estoque.ObterAsync(new(2026, 11, 1), default)).Valor;
        await estoque.SalvarAsync(new(new(2026, 11, 1), [new LinhaDeEstoque(1, 0m, "nota"), new LinhaDeEstoque(2, 5m, null)]), default);

        var obra = Assert.Single(mes.Obras);
        Assert.Null(obra.Valor);
        Assert.Equal(new DateOnly(2026, 10, 1), obra.MesAnterior);
        Assert.Equal("PUT /api/estoque", _api.Pedidos[1]);
        Assert.Equal(
            """{"mes":"2026-11","linhas":[{"obra_id":1,"valor":0,"observacao":"nota"},{"obra_id":2,"valor":5,"observacao":null}]}""",
            _api.Corpos[1]);
    }

    private sealed class RelogioFixo(DateTimeOffset agora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => agora;
    }
}
