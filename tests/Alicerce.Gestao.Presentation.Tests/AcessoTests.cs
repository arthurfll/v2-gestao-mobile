using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Infrastructure.Simulacao;
using Alicerce.Gestao.Presentation.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

public class AcessoTests
{
    private readonly ArmazenamentoEmMemoria _armazenamento = new();
    private readonly NavegacaoFalsa _navegacao = new();
    private readonly SessaoAtual _sessao = new(new CacheDeConsultas());
    private readonly AutenticacaoSimulada _autenticacao;
    private readonly CoordenadorDeRaiz _coordenador;

    public AcessoTests()
    {
        _autenticacao = new(_armazenamento, TimeProvider.System);
        _coordenador = new(_sessao, _navegacao);
    }

    private EntradaViewModel Entrada() => new(new Entrar(_autenticacao, _sessao), new AvisoDeAmbiente(null));

    private Sair CasoSair() => new(_autenticacao, _armazenamento, _sessao);

    [Fact]
    public void Entrar_so_habilita_com_email_e_senha()
    {
        var tela = Entrada();
        Assert.False(tela.EntrarCommand.CanExecute(null));

        tela.Email = "admin@exemplo.com";
        tela.Senha = "x";

        Assert.True(tela.EntrarCommand.CanExecute(null));
    }

    [Fact]
    public async Task Senha_errada_mostra_a_mensagem_e_nao_navega()
    {
        var tela = Entrada();
        (tela.Email, tela.Senha) = ("admin@exemplo.com", "errada");

        await tela.EntrarCommand.ExecuteAsync(null);

        Assert.Equal("E-mail ou senha incorretos.", tela.Erro);
        Assert.Empty(_navegacao.Raizes);
    }

    [Fact]
    public async Task Primeiro_acesso_passa_pela_troca_de_senha_ate_o_menu_e_sair_volta()
    {
        var entrada = Entrada();
        (entrada.Email, entrada.Senha) = ("novo@exemplo.com", ContasSimuladas.Senha);
        await entrada.EntrarCommand.ExecuteAsync(null);

        var troca = new TrocaDeSenhaViewModel(new TrocarSenha(_autenticacao, _armazenamento, _sessao), CasoSair());
        (troca.Atual, troca.Nova, troca.Repeticao) = (ContasSimuladas.Senha, "OutraSenha2026", "diferente");
        Assert.True(troca.NaoConferem);
        Assert.False(troca.SalvarCommand.CanExecute(null));
        troca.Repeticao = "OutraSenha2026";
        await troca.SalvarCommand.ExecuteAsync(null);
        await troca.SairCommand.ExecuteAsync(null);

        Assert.Equal([Raiz.TrocaDeSenha, Raiz.Principal, Raiz.Entrada], _navegacao.Raizes);
        Assert.Equal(string.Empty, entrada.Senha);
        Assert.Equal(string.Empty, troca.Nova);
    }

    [Fact]
    public async Task Inicializacao_sem_sessao_vai_para_a_entrada()
    {
        var tela = new InicializacaoViewModel(new RestaurarSessao(_autenticacao, _armazenamento, _sessao), _coordenador);

        await tela.IniciarCommand.ExecuteAsync(null);

        Assert.Equal([Raiz.Entrada], _navegacao.Raizes);
        Assert.False(tela.TemErro);
    }
}
