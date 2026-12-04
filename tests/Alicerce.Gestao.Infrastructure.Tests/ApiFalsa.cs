using System.Net;
using System.Text;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Tests;

/// <summary>O cliente da API completo (sessão, memória, tradução de erros) contra um servidor falso.</summary>
internal sealed class ApiFalsa : HttpMessageHandler
{
    private readonly Queue<(HttpStatusCode Status, string Corpo)> _respostas = new();

    public ApiFalsa(bool somenteLeitura = false)
    {
        Sessao = new SessaoAtual(Cache);
        Sessao.Definir(new Usuario(
            "Pessoa", "p@exemplo.com", "FINANCEIRO", false, EtapaLogin.Ok, EscopoObras.Todas,
            new Dictionary<string, NivelAcesso>()));
        var opcoes = new OpcoesDaApi(
            new Uri("https://api.exemplo.com"), "AlicerceGestao/teste", false, somenteLeitura: somenteLeitura);
        var handler = new SessaoHttpHandler(Armazenamento, Sessao, Sessao, opcoes) { InnerHandler = this };
        Cliente = new ClienteApi(new HttpClient(handler) { BaseAddress = opcoes.Endereco }, Cache, opcoes);
    }

    public ArmazenamentoEmMemoria Armazenamento { get; } = new() { Token = "abc" };

    public CacheDeConsultas Cache { get; } = new();

    public SessaoAtual Sessao { get; }

    public ClienteApi Cliente { get; }

    /// <summary>Cada chamada como "MÉTODO /caminho?query".</summary>
    public List<string> Pedidos { get; } = [];

    public List<string?> Corpos { get; } = [];

    public bool SemRede { get; set; }

    /// <summary>Segura a resposta até o teste liberar.</summary>
    public TaskCompletionSource? Porteira { get; set; }

    /// <summary>As respostas saem na ordem; a última se repete.</summary>
    public ApiFalsa Responder(string corpo, HttpStatusCode status = HttpStatusCode.OK)
    {
        _respostas.Enqueue((status, corpo));
        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (SemRede)
        {
            throw new HttpRequestException("sem rede");
        }

        Pedidos.Add($"{request.Method} {request.RequestUri!.PathAndQuery}");
        Corpos.Add(request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken));
        var (status, corpo) = _respostas.Count > 1 ? _respostas.Dequeue() : _respostas.Peek();
        if (Porteira is { } porteira)
        {
            await porteira.Task;
        }

        return new HttpResponseMessage(status) { Content = new StringContent(corpo, Encoding.UTF8, "application/json") };
    }
}
