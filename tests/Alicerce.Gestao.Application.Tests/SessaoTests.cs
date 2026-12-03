using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Tests;

public class SessaoTests
{
    private readonly ArmazenamentoEmMemoria _armazenamento = new() { Token = "t" };
    private readonly AutenticacaoFalsa _autenticacao = new();
    private readonly SessaoAtual _sessao = new(new CacheDeConsultas());

    private RestaurarSessao Restaurar() => new(_autenticacao, _armazenamento, _sessao);

    [Fact]
    public async Task Sem_token_nao_consulta_o_servidor()
    {
        _armazenamento.Token = null;

        Assert.Null(await Restaurar().ExecutarAsync(default));
        Assert.Null(_sessao.Usuario);
        Assert.Equal(0, _autenticacao.Consultas);
    }

    [Fact]
    public async Task Falha_de_rede_mantem_o_token_para_tentar_de_novo()
    {
        _autenticacao.Resposta = Resultado<Usuario>.Erro(TipoDeFalha.SemConexao, "sem rede");

        var falha = await Restaurar().ExecutarAsync(default);

        Assert.Equal("sem rede", falha?.Mensagem);
        Assert.Equal("t", _armazenamento.Token);
    }

    [Fact]
    public async Task Sessao_recusada_apaga_o_token()
    {
        _autenticacao.Resposta = Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Sessão expirada");

        Assert.Null(await Restaurar().ExecutarAsync(default));
        Assert.Null(_armazenamento.Token);
    }

    [Fact]
    public async Task Sair_esquece_a_sessao_mesmo_se_o_servidor_falhar()
    {
        _sessao.Definir(Usuarios.Criar());
        _autenticacao.FalharAoSair = true;

        await Assert.ThrowsAsync<HttpRequestException>(
            () => new Sair(_autenticacao, _armazenamento, _sessao).ExecutarAsync(default));

        Assert.Null(_sessao.Usuario);
        Assert.Null(_armazenamento.Token);
    }

    [Fact]
    public void Aviso_de_mudanca_so_quando_algo_muda()
    {
        var avisos = 0;
        _sessao.Mudou += (_, _) => avisos++;

        _sessao.Definir(Usuarios.Criar());
        _sessao.Definir(Usuarios.Criar());
        _sessao.Expirar();

        Assert.Equal(2, avisos);
    }
}
