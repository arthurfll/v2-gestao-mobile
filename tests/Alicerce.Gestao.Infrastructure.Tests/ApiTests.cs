using System.Net;
using System.Text;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Tests;

/// <summary>Cliente da API contra um servidor falso, com amostras sintéticas.</summary>
public class ApiTests
{
    private const string Estado = """
        {"etapa":"ok","nome":"Pessoa","email":"p@exemplo.com","perfil":"FINANCEIRO","superadmin":false,
         "permissoes":{"saldo":"LANCAR","folha":"VER","obras":"NAO"},"escopo":"LISTA"}
        """;

    private readonly ArmazenamentoEmMemoria _armazenamento = new();
    private readonly ServidorFalso _servidor = new();
    private readonly SessaoAtual _sessao;
    private readonly AutenticacaoApi _api;
    private readonly ClienteApi _cliente;

    public ApiTests()
    {
        var cache = new CacheDeConsultas();
        _sessao = new SessaoAtual(cache);
        var opcoes = new OpcoesDaApi(new Uri("https://api.exemplo.com"), "AlicerceGestao/teste", false);
        var handler = new SessaoHttpHandler(_armazenamento, _sessao, _sessao, opcoes) { InnerHandler = _servidor };
        _cliente = new ClienteApi(new HttpClient(handler) { BaseAddress = opcoes.Endereco }, cache, opcoes);
        _api = new AutenticacaoApi(_cliente);
    }

    [Fact]
    public async Task Entrar_envia_os_cabecalhos_guarda_o_cookie_e_mapeia_o_estado()
    {
        _servidor.Responder(HttpStatusCode.OK, Estado, "gestao_sid=abc; HttpOnly; Max-Age=43200; Path=/");

        var resultado = await _api.EntrarAsync("p@exemplo.com", "x", default);

        var pedido = _servidor.Ultimo!;
        Assert.Equal("1", Assert.Single(pedido.Headers.GetValues("X-Gestao")));
        Assert.False(pedido.Headers.Contains("Origin"));
        Assert.Equal("""{"email":"p@exemplo.com","senha":"x"}""", _servidor.Corpo);
        Assert.Equal("abc", _armazenamento.Token);
        var usuario = resultado.Valor;
        Assert.Equal(EscopoObras.Lista, usuario.Escopo);
        Assert.True(usuario.Pode(Telas.Saldo, NivelAcesso.Lancar));
        Assert.False(usuario.Pode(Telas.Obras));
    }

    [Fact]
    public async Task Leitura_leva_o_cookie_e_nao_leva_o_cabecalho_de_escrita()
    {
        _armazenamento.Token = "abc";
        _servidor.Responder(HttpStatusCode.OK, Estado);

        await _api.ObterUsuarioAsync(default);

        Assert.Equal("gestao_sid=abc", Assert.Single(_servidor.Ultimo!.Headers.GetValues("Cookie")));
        Assert.False(_servidor.Ultimo!.Headers.Contains("X-Gestao"));
    }

    [Theory]
    [InlineData(401, """{"detail":"E-mail ou senha incorretos."}""", TipoDeFalha.NaoAutenticado, "E-mail ou senha incorretos.")]
    [InlineData(423, """{"detail":"Acesso bloqueado."}""", TipoDeFalha.Bloqueado, "Acesso bloqueado.")]
    [InlineData(422, """{"detail":[{"msg":"campo a"},{"msg":"campo b"}]}""", TipoDeFalha.DadosInvalidos, "Dados inválidos: campo a; campo b")]
    [InlineData(429, "<html></html>", TipoDeFalha.MuitasTentativas, "Muitas tentativas. Aguarde um minuto.")]
    [InlineData(502, "<html></html>", TipoDeFalha.Servidor, "Erro 502")]
    public async Task Erros_viram_falha_com_a_mensagem_do_servidor(int status, string corpo, TipoDeFalha tipo, string mensagem)
    {
        _servidor.Responder((HttpStatusCode)status, corpo);

        var resultado = await _api.EntrarAsync("p@exemplo.com", "x", default);

        Assert.Equal(new Falha(tipo, mensagem), resultado.Falha);
    }

    [Fact]
    public async Task Sem_rede_vira_falha_de_conexao()
    {
        _servidor.SemRede = true;

        var resultado = await _api.ObterUsuarioAsync(default);

        Assert.Equal(TipoDeFalha.SemConexao, resultado.Falha?.Tipo);
    }

    [Fact]
    public async Task Sair_apaga_o_cookie_removido_pelo_servidor()
    {
        _armazenamento.Token = "abc";
        _servidor.Responder(HttpStatusCode.OK, """{"ok":true}""", "gestao_sid=\"\"; Max-Age=0; Path=/");

        await _api.SairAsync(default);

        Assert.Null(_armazenamento.Token);
    }

    [Theory]
    [InlineData("http://api.exemplo.com", true)]
    [InlineData("http://localhost:8080", false)]
    public void Http_sem_criptografia_so_em_endereco_local_e_quando_permitido(string endereco, bool permitir) =>
        Assert.Throws<ArgumentException>(() => new OpcoesDaApi(new Uri(endereco), "a", permitir));

    [Fact]
    public async Task Recusa_atrasada_do_token_anterior_nao_apaga_o_login_novo()
    {
        _armazenamento.Token = "antigo";
        _servidor.Responder(HttpStatusCode.Unauthorized, """{"detail":"Sessão expirada"}""");
        _servidor.AoReceber = () => _armazenamento.Token = "novo";

        await _cliente.EscreverAsync(
            HttpMethod.Put, "/api/saldo", new CorpoVazioDto(), JsonDeAutenticacao.Default.CorpoVazioDto,
            JsonDeAutenticacao.Default.SaidaDto, default);

        Assert.Equal("novo", _armazenamento.Token);
    }

    [Fact]
    public async Task Acesso_recusado_pede_a_revalidacao_uma_vez_sem_repetir_a_chamada()
    {
        var avisos = 0;
        _sessao.AcessoRecusado += (_, _) => avisos++;
        var idas = 0;
        _servidor.AoReceber = () => idas++;
        _servidor.Responder(HttpStatusCode.Forbidden, """{"detail":"Sem permissão para esta área"}""");

        await _cliente.EscreverAsync(
            HttpMethod.Put, "/api/saldo", new CorpoVazioDto(), JsonDeAutenticacao.Default.CorpoVazioDto,
            JsonDeAutenticacao.Default.SaidaDto, default);

        Assert.Equal((1, 1), (avisos, idas));
    }

    private sealed class ServidorFalso : HttpMessageHandler
    {
        private HttpStatusCode _status = HttpStatusCode.OK;
        private string _resposta = "{}";
        private string? _cookie;

        public bool SemRede { get; set; }

        public Action? AoReceber { get; set; }

        public HttpRequestMessage? Ultimo { get; private set; }

        public string? Corpo { get; private set; }

        public void Responder(HttpStatusCode status, string resposta, string? cookie = null) =>
            (_status, _resposta, _cookie) = (status, resposta, cookie);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (SemRede)
            {
                throw new HttpRequestException("sem rede");
            }

            Ultimo = request;
            AoReceber?.Invoke();
            Corpo = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            var resposta = new HttpResponseMessage(_status)
            {
                Content = new StringContent(_resposta, Encoding.UTF8, "application/json"),
            };
            if (_cookie is not null)
            {
                resposta.Headers.Add("Set-Cookie", _cookie);
            }

            return resposta;
        }
    }
}
