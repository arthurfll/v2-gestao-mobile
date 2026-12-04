using System.Net;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

namespace Alicerce.Gestao.Infrastructure.Tests;

/// <summary>A base de leitura (memória da sessão e formato inesperado), exercitada pelo estoque.</summary>
public class LeituraDaApiTests
{
    private static readonly DateOnly Mes = new(2026, 11, 1);

    private const string Vazio = """
        {"mes":"2026-11","obras":[],"lancado":false,"salvo_por":null,"salvo_em":null,"meses_lancados":[],"pode_editar":false}
        """;

    private readonly ApiFalsa _api = new();

    private EstoqueApi Estoque => new(_api.Cliente);

    [Fact]
    public async Task Chamadas_iguais_simultaneas_vao_uma_vez_ao_servidor()
    {
        _api.Responder(Vazio).Porteira = new();

        var primeira = Estoque.ObterAsync(Mes, default);
        var segunda = Estoque.ObterAsync(Mes, default);
        _api.Porteira!.SetResult();

        Assert.True((await primeira).Sucesso);
        Assert.True((await segunda).Sucesso);
        Assert.Equal(["GET /api/estoque?mes=2026-11"], _api.Pedidos);
    }

    [Fact]
    public async Task Falha_nao_fica_guardada()
    {
        _api.Responder("""{"detail":"Erro no banco."}""", HttpStatusCode.InternalServerError).Responder(Vazio);

        var primeira = await Estoque.ObterAsync(Mes, default);
        var segunda = await Estoque.ObterAsync(Mes, default);

        Assert.Equal(new Falha(TipoDeFalha.Servidor, "Erro no banco."), primeira.Falha);
        Assert.True(segunda.Sucesso);
    }

    [Fact]
    public async Task Escrita_durante_o_voo_refaz_a_leitura()
    {
        _api.Responder(Vazio).Porteira = new();

        var leitura = Estoque.ObterAsync(Mes, default);
        _api.Cache.AposEscrita("/api/estoque");
        _api.Porteira!.SetResult();

        Assert.True((await leitura).Sucesso);
        Assert.Equal(2, _api.Pedidos.Count);
    }

    [Fact]
    public async Task Troca_de_sessao_durante_o_voo_descarta_a_resposta()
    {
        _api.Responder(Vazio).Porteira = new();

        var leitura = Estoque.ObterAsync(Mes, default);
        _api.Sessao.Definir(new Usuario(
            "Outra", "o@exemplo.com", "X", false, EtapaLogin.Ok, EscopoObras.Todas, new Dictionary<string, NivelAcesso>()));
        _api.Porteira!.SetResult();

        await Assert.ThrowsAsync<RespostaAntigaException>(() => leitura);
        Assert.Single(_api.Pedidos);
    }

    [Theory]
    // campo esperado ausente
    [InlineData("""{"mes":"2026-11","obras":[],"lancado":false,"salvo_por":null,"salvo_em":null,"meses_lancados":[]}""")]
    // nulo onde não pode
    [InlineData("""{"mes":"2026-11","obras":null,"lancado":false,"salvo_por":null,"salvo_em":null,"meses_lancados":[],"pode_editar":false}""")]
    // data em outro formato
    [InlineData("""{"mes":"11/2026","obras":[],"lancado":false,"salvo_por":null,"salvo_em":null,"meses_lancados":[],"pode_editar":false}""")]
    [InlineData("<html></html>")]
    public async Task Formato_inesperado_vira_falha_e_nunca_zero(string corpo)
    {
        _api.Responder(corpo);

        var resposta = await Estoque.ObterAsync(Mes, default);

        Assert.Equal(new Falha(TipoDeFalha.Servidor, "O servidor devolveu uma resposta inesperada."), resposta.Falha);
    }

    [Fact]
    public async Task Campo_novo_e_ignorado()
    {
        _api.Responder("""
            {"mes":"2026-11","obras":[],"lancado":false,"salvo_por":null,"salvo_em":null,"meses_lancados":[],
             "pode_editar":true,"novidade":{"a":1}}
            """);

        Assert.True((await Estoque.ObterAsync(Mes, default)).Valor.PodeEditar);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, TipoDeFalha.NaoAutenticado)]
    [InlineData(HttpStatusCode.Forbidden, TipoDeFalha.SemPermissao)]
    public async Task Recusas_do_servidor(HttpStatusCode status, TipoDeFalha tipo)
    {
        _api.Responder("""{"detail":"x"}""", status);

        Assert.Equal(tipo, (await Estoque.ObterAsync(Mes, default)).Falha?.Tipo);
    }

    [Fact]
    public async Task Sem_rede()
    {
        _api.SemRede = true;

        Assert.Equal(TipoDeFalha.SemConexao, (await Estoque.ObterAsync(Mes, default)).Falha?.Tipo);
    }

    [Fact]
    public async Task Cancelamento_continua_sendo_excecao()
    {
        _api.Responder(Vazio).Porteira = new();
        using var cancelamento = new CancellationTokenSource();

        var leitura = Estoque.ObterAsync(Mes, cancelamento.Token);
        await cancelamento.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => leitura);
    }
}
