using System.Net;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;
using Alicerce.Gestao.Infrastructure.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Infrastructure.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;
using Alicerce.Gestao.Infrastructure.Inicio;

namespace Alicerce.Gestao.Infrastructure.Tests;

/// <summary>
/// As leituras de análise. O mapeamento campo a campo é conferido pelos testes de paridade (Presentation), que
/// passam pelos mesmos mapeadores; aqui ficam rota, listas vazias, arrays posicionais e Início.
/// </summary>
public class AnalisesApiTests
{
    private const string Tesouraria = """
        {"hoje":"2026-12-03","contas":[],"estoque":[],"receber":[],"vencidos":[],"pagar_semanas":[],"pagar_grupos":[],
         "realizado":[],"realizado_semanas":[],"titulos":TITULOS,"saidas_meses":[],"medido":[],"curva_receb":[],
         "gasto_obras":[],"medido_obras":[],"centro_contrato":{},"centros_excluidos":[],"erp_atualizado":null}
        """;

    private readonly ApiFalsa _api = new();

    [Fact]
    public async Task Tesouraria_vazia()
    {
        _api.Responder(Tesouraria.Replace("TITULOS", "[]"));

        var dados = (await new TesourariaApi(_api.Cliente).ObterAsync(default)).Valor;

        Assert.Equal(["GET /api/tesouraria"], _api.Pedidos);
        Assert.Null(dados.ErpAtualizado);
        Assert.Empty(dados.Titulos);
    }

    [Theory]
    [InlineData("""[["2026-12-03","Credor",10.5,"a","obra","G90","h"]]""")] // coluna a menos
    [InlineData("""[["2026-12-03","Credor",10.5,"a","obra","G90","h",0,"extra"]]""")] // coluna a mais
    [InlineData("""[["2026-12-03","Credor",null,"a","obra","G90","h",0]]""")] // valor em branco
    [InlineData("""[["2026-12-03",null,10.5,"a","obra","G90","h",0]]""")] // texto ausente
    public async Task Linha_posicional_fora_do_formato_e_falha(string titulos)
    {
        _api.Responder(Tesouraria.Replace("TITULOS", titulos));

        var resposta = await new TesourariaApi(_api.Cliente).ObterAsync(default);

        Assert.Equal("O servidor devolveu uma resposta inesperada.", resposta.Falha?.Mensagem);
    }

    [Fact]
    public async Task Folha_vazia()
    {
        _api.Responder("""
            {"hoje":"2026-12-03","mes":[],"folha_centro":[],"contrato_centro":[],"medido":[],"a_pagar":[],"lanc":[],
             "centros_excluidos":[],"d13":{"2026":[1.5,2]}}
            """);

        var dados = (await new FolhaApi(_api.Cliente).ObterAsync(default)).Valor;

        Assert.Equal(["GET /api/folha"], _api.Pedidos);
        Assert.Equal(1.5m, dados.DecimoTerceiro[2026].AntesDeNovembro);
    }

    [Fact]
    public async Task Contas_a_pagar_sem_saldo_lancado()
    {
        _api.Responder("""
            {"hoje":"2026-12-03","creditos":[],"t":[],"div_paga":[],"limites":[],
             "caixa":{"em_conta":0,"folga":0,"d":null},"recebido_12m":0,"obras":[],"centros_excluidos":[]}
            """);

        var dados = (await new ContasAPagarApi(_api.Cliente).ObterAsync(default)).Valor;

        Assert.Equal(["GET /api/contaspagar"], _api.Pedidos);
        Assert.Null(dados.Caixa.Data);
    }

    [Fact]
    public async Task Fluxo_com_indice_que_nao_existe_e_falha()
    {
        _api.Responder("""
            {"hoje":"2026-12-03","p":[["2026-01-02",1,"k",3,0,0,"G","pj","","1","h"]],"e":[],"f":{},"obras":["o"],
             "grupos":["g"],"subs":[""],"centros_excluidos":[]}
            """);

        var resposta = await new FluxoDeCaixaApi(_api.Cliente).ObterAsync(default);

        Assert.Equal(["GET /api/fluxo"], _api.Pedidos);
        Assert.Equal(TipoDeFalha.Servidor, resposta.Falha?.Tipo);
    }

    [Fact]
    public async Task Painel_de_contratos()
    {
        _api.Responder("""
            {"hoje":"2026-12-03","contratos":[{"id":1,"nome":"C","situacao":"ATIVA","valor":null,"aditivo":null}],
             "cidades":[{"id":1,"cidade":"Cidade"}],
             "obras":[{"id":2,"contrato":1,"nome":"O","codigo":null,"orgao":"OUTRO","ativa":true}],
             "medicoes":[{"id":3,"obra":2,"tipo":"REAJUSTE","bm":null,"comp":"2026-10-01","bruto":100.0,"ret":0.0,
               "status":"S","prot":false,"processo":null,"protocolo":null,"unidade":null,"situacao":null,
               "tramitou":"2026-11-02T00:00:00","entrega":null,"paga":false,"rec_erp":null,"ult_rec":null,"pendente":null}],
             "recebimentos":[],"centros":[{"contrato":1,"sk":5,"nome":"N","origem":"AMBOS","g90":"1","informakon":null}],
             "obra_centro":[]}
            """);

        var dados = (await new PainelDeContratosApi(_api.Cliente).ObterAsync(default)).Valor;

        Assert.Equal(["GET /api/painel/contratos"], _api.Pedidos);
        Assert.Null(dados.Contratos[0].Valor);
        var medicao = Assert.Single(dados.Medicoes);
        Assert.Equal(TipoDeMedicao.Reajuste, medicao.Tipo);
        Assert.Equal(new DateOnly(2026, 11, 2), medicao.Tramitou);
        Assert.Null(medicao.Pendente);
    }

    [Theory]
    [InlineData("""{"hoje":"2026-12-03"}""", null, false)]
    [InlineData("""{"hoje":"2026-12-03","compras_erro":false,"compras_atrasados":"Nenhum atraso","compras_total_ano":12.5}""", "Nenhum atraso", false)]
    [InlineData("""{"hoje":"2026-12-03","compras_erro":true}""", "Números de Compras indisponíveis — confira a carga do ERP/DataMart e tente novamente", true)]
    public async Task Numeros_do_inicio(string corpo, string? situacao, bool indisponivel)
    {
        _api.Responder(corpo);

        var numeros = (await new NumerosDoInicioApi(_api.Cliente).ObterAsync(default)).Valor;

        Assert.Equal(["GET /api/painel/inicio"], _api.Pedidos);
        Assert.Equal(situacao, numeros.Compras?.Situacao);
        Assert.Equal(indisponivel, numeros.Compras?.Indisponivel ?? false);
    }

    [Fact]
    public async Task Sem_permissao_na_leitura_mostra_a_mensagem_do_servidor()
    {
        _api.Responder("""{"detail":"Sem permissão para esta área"}""", HttpStatusCode.Forbidden);

        var resposta = await new FolhaApi(_api.Cliente).ObterAsync(default);

        Assert.Equal(new Falha(TipoDeFalha.SemPermissao, "Sem permissão para esta área"), resposta.Falha);
    }

    private const string ResultadoVazio = """
        {"hoje":"2026-12-03","restrito":false,"contratos":[],"centros":{},"med":MEDICOES,"eco":[],"pago":[],"rec":[],
         "apagar":{},"forn":[],"centros_excluidos":[]}
        """;

    [Fact]
    public async Task Resultado_sem_os_campos_opcionais_continua_incompleto()
    {
        _api.Responder(ResultadoVazio.Replace("MEDICOES", "[]"));

        var dados = (await new ResultadoApi(_api.Cliente).ObterAsync(default)).Valor;

        Assert.Equal(["GET /api/resultado"], _api.Pedidos);

        // Ausente é diferente de vazio: é o que deixa a Financeira "a conferir".
        Assert.Null(dados.LiquidosRecebidos);
        Assert.Null(dados.Conciliacao);
        Assert.Empty(dados.Eventos);
        Assert.Empty(dados.Estoque);
    }

    [Theory]
    [InlineData("""[[1,2,3,"M","2026-01",100,"",0,null,93,null,0]]""")] // coluna a menos
    [InlineData("""[[1,2,3,"X","2026-01",100,"",0,null,93,null,0,null]]""")] // tipo desconhecido
    [InlineData("""[[1,2,3,"M","2026-01",null,"",0,null,93,null,0,null]]""")] // valor em branco
    [InlineData("""[[1,2,3,"M","2026-01",100,"",0,null,93,null,2,null]]""")] // marca fora de 0 e 1
    public async Task Resultado_fora_do_formato_e_falha(string medicoes)
    {
        _api.Responder(ResultadoVazio.Replace("MEDICOES", medicoes));

        var resposta = await new ResultadoApi(_api.Cliente).ObterAsync(default);

        Assert.Equal("O servidor devolveu uma resposta inesperada.", resposta.Falha?.Mensagem);
    }

    [Fact]
    public async Task Resultado_sem_permissao()
    {
        _api.Responder("""{"detail":"Sem permissão"}""", HttpStatusCode.Forbidden);

        var resposta = await new ResultadoApi(_api.Cliente).ObterAsync(default);

        Assert.Equal(TipoDeFalha.SemPermissao, resposta.Falha?.Tipo);
    }

}
