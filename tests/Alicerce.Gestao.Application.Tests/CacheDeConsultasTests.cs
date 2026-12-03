using Alicerce.Gestao.Application.Cache;

namespace Alicerce.Gestao.Application.Tests;

public class CacheDeConsultasTests
{
    private const string Saldo = "/api/saldo?data=2026-01-02";
    private readonly CacheDeConsultas _cache = new();

    public CacheDeConsultasTests() => _cache.SincronizarSessao(Usuarios.Criar());

    [Fact]
    public async Task Chamadas_iguais_simultaneas_vao_uma_vez_a_origem()
    {
        var origem = new TaskCompletionSource<string>();
        var idas = 0;
        Task<string> Origem()
        {
            idas++;
            return origem.Task;
        }

        var primeira = _cache.BuscarAsync(Saldo, Origem, default);
        var segunda = _cache.BuscarAsync(Saldo, Origem, default);
        origem.SetResult("dado");

        Assert.Equal("dado", await primeira);
        Assert.Equal("dado", await segunda);
        Assert.Equal(1, idas);
        Assert.True(_cache.TentarLer<string>(Saldo, out var guardado));
        Assert.Equal("dado", guardado);
    }

    [Fact]
    public async Task Troca_de_usuario_limpa_a_memoria_e_descarta_o_que_estava_em_voo()
    {
        await _cache.BuscarAsync("/api/folha", () => Task.FromResult("antigo"), default);
        var origem = new TaskCompletionSource<string>();
        var emVoo = _cache.BuscarAsync(Saldo, () => origem.Task, default);

        _cache.SincronizarSessao(Usuarios.Criar(email: "b@exemplo.com"));
        origem.SetResult("do usuário anterior");

        await Assert.ThrowsAsync<RespostaAntigaException>(() => emVoo);
        Assert.False(_cache.TentarLer<string>("/api/folha", out _));
        Assert.False(_cache.TentarLer<string>(Saldo, out _));
    }

    [Fact]
    public async Task Escrita_apaga_somente_as_consultas_dependentes()
    {
        await _cache.BuscarAsync("/api/tesouraria", () => Task.FromResult("t"), default);
        await _cache.BuscarAsync("/api/compras/resumo", () => Task.FromResult("c"), default);
        IReadOnlyList<string> avisadas = [];
        _cache.Invalidado += (_, consultas) => avisadas = consultas;

        _cache.AposEscrita("/api/saldo");

        Assert.False(_cache.TentarLer<string>("/api/tesouraria", out _));
        Assert.True(_cache.TentarLer<string>("/api/compras/resumo", out _));
        Assert.Contains("/api/contaspagar", avisadas);
    }

    [Fact]
    public async Task Resposta_anterior_a_uma_escrita_e_descartada()
    {
        var origem = new TaskCompletionSource<string>();
        var emVoo = _cache.BuscarAsync(Saldo, () => origem.Task, default);

        _cache.AposEscrita("/api/saldo");
        origem.SetResult("velho");

        await Assert.ThrowsAsync<RespostaAntigaException>(() => emVoo);
    }

    [Theory]
    [InlineData("/api/medicoes/calcular")]
    [InlineData("/api/fluxo/exportar")]
    [InlineData("/api/auth/entrar")]
    public void Leituras_feitas_por_post_nao_invalidam(string caminho) =>
        Assert.Empty(DependenciasDeEscrita.De(caminho));

    [Fact]
    public async Task Falha_nao_fica_guardada()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => _cache.BuscarAsync<string>(
            Saldo, () => Task.FromException<string>(new InvalidOperationException()), default));

        Assert.Equal("agora", await _cache.BuscarAsync(Saldo, () => Task.FromResult("agora"), default));
    }

    [Fact]
    public async Task Cancelar_desiste_so_da_propria_espera()
    {
        var origem = new TaskCompletionSource<string>();
        using var cancelamento = new CancellationTokenSource();
        var cancelada = _cache.BuscarAsync(Saldo, () => origem.Task, cancelamento.Token);
        var mantida = _cache.BuscarAsync(Saldo, () => origem.Task, default);

        await cancelamento.CancelAsync();
        origem.SetResult("dado");

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelada);
        Assert.Equal("dado", await mantida);
    }
}
