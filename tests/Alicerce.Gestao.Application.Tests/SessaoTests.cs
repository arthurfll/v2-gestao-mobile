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
    public async Task Troca_de_senha_com_sessao_vencida_volta_a_entrada()
    {
        _sessao.Definir(Usuarios.Criar(etapa: EtapaLogin.TrocarSenha));
        _autenticacao.RespostaDaTroca = Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Sessão expirada");
        _autenticacao.Resposta = Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Sessão expirada");

        await new TrocarSenha(_autenticacao, _armazenamento, _sessao).ExecutarAsync("a", "b", default);

        Assert.Null(_sessao.Usuario);
        Assert.Null(_armazenamento.Token);
    }

    [Fact]
    public async Task Senha_atual_errada_mantem_a_sessao()
    {
        _sessao.Definir(Usuarios.Criar(etapa: EtapaLogin.TrocarSenha));
        _autenticacao.RespostaDaTroca = Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Senha atual incorreta.");

        var resultado = await new TrocarSenha(_autenticacao, _armazenamento, _sessao).ExecutarAsync("a", "b", default);

        Assert.Equal("Senha atual incorreta.", resultado.Falha?.Mensagem);
        Assert.NotNull(_sessao.Usuario);
        Assert.Equal("t", _armazenamento.Token);
    }

    [Fact]
    public async Task Revalidar_atualiza_as_permissoes()
    {
        _sessao.Definir(Usuarios.Criar());
        _autenticacao.Resposta = Resultado<Usuario>.Ok(Usuarios.Criar(permissoes: (Telas.Saldo, NivelAcesso.Ver)));

        await Revalidar().ExecutarAsync(() => Task.FromResult(true), default);

        Assert.True(_sessao.Usuario!.Pode(Telas.Saldo));
    }

    [Fact]
    public async Task Revalidar_sem_rede_nao_desloga()
    {
        _sessao.Definir(Usuarios.Criar());
        _autenticacao.Resposta = Resultado<Usuario>.Erro(TipoDeFalha.SemConexao, "sem rede");

        await Revalidar().ExecutarAsync(() => Task.FromResult(true), default);

        Assert.NotNull(_sessao.Usuario);
        Assert.Equal("t", _armazenamento.Token);
    }

    [Fact]
    public async Task Revalidar_sessao_recusada_volta_a_entrada()
    {
        _sessao.Definir(Usuarios.Criar());
        _autenticacao.Resposta = Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Sessão expirada");

        await Revalidar().ExecutarAsync(() => Task.FromResult(true), default);

        Assert.Null(_sessao.Usuario);
        Assert.Null(_armazenamento.Token);
    }

    [Fact]
    public async Task Mudanca_de_acesso_adiada_mantem_o_menu_atual()
    {
        _sessao.Definir(Usuarios.Criar());
        _autenticacao.Resposta = Resultado<Usuario>.Ok(Usuarios.Criar(perfil: "Y"));

        await Revalidar().ExecutarAsync(() => Task.FromResult(false), default);

        Assert.Equal("X", _sessao.Usuario!.Perfil);
    }

    [Fact]
    public async Task Sem_mudanca_nada_e_perguntado()
    {
        _sessao.Definir(Usuarios.Criar());
        var perguntas = 0;

        await Revalidar().ExecutarAsync(() => Task.FromResult(++perguntas > 0), default);

        Assert.Equal(0, perguntas);
    }

    private RevalidarSessao Revalidar() => new(_autenticacao, _armazenamento, _sessao);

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
