using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Infrastructure.Simulacao;

namespace Alicerce.Gestao.Infrastructure.Tests;

public class SimulacaoTests
{
    private readonly ArmazenamentoEmMemoria _armazenamento = new();
    private readonly Relogio _relogio = new();
    private readonly AutenticacaoSimulada _autenticacao;

    public SimulacaoTests() => _autenticacao = new(_armazenamento, _relogio);

    [Fact]
    public async Task Entrar_guarda_token_e_a_sessao_e_restaurada_por_ele()
    {
        await _autenticacao.EntrarAsync("Financeiro@exemplo.com", ContasSimuladas.Senha, default);

        var restaurado = await new AutenticacaoSimulada(_armazenamento, _relogio).ObterUsuarioAsync(default);

        Assert.Equal("FINANCEIRO", restaurado.Valor.Perfil);
    }

    [Fact]
    public async Task Quinto_erro_bloqueia_por_quinze_minutos()
    {
        for (var i = 0; i < 5; i++)
        {
            await _autenticacao.EntrarAsync("admin@exemplo.com", "errada", default);
        }

        var bloqueada = await _autenticacao.EntrarAsync("admin@exemplo.com", ContasSimuladas.Senha, default);
        _relogio.Agora += TimeSpan.FromMinutes(16);
        var liberada = await _autenticacao.EntrarAsync("admin@exemplo.com", ContasSimuladas.Senha, default);

        Assert.Equal(TipoDeFalha.Bloqueado, bloqueada.Falha?.Tipo);
        Assert.True(liberada.Sucesso);
    }

    [Theory]
    [InlineData("curta", "A senha precisa ter pelo menos 12 caracteres.")]
    [InlineData("semmaiusculas123", "Use letras maiúsculas, minúsculas e números.")]
    [InlineData(ContasSimuladas.Senha, "A nova senha precisa ser diferente da atual.")]
    public async Task Troca_de_senha_recusa_como_o_servidor(string nova, string mensagem)
    {
        await _autenticacao.EntrarAsync("novo@exemplo.com", ContasSimuladas.Senha, default);

        var resultado = await _autenticacao.TrocarSenhaAsync(ContasSimuladas.Senha, nova, default);

        Assert.Equal(mensagem, resultado.Falha?.Mensagem);
    }

    [Fact]
    public async Task Troca_de_senha_libera_o_acesso()
    {
        var entrada = await _autenticacao.EntrarAsync("novo@exemplo.com", ContasSimuladas.Senha, default);

        var troca = await _autenticacao.TrocarSenhaAsync(ContasSimuladas.Senha, "OutraSenha2026", default);

        Assert.Equal(EtapaLogin.TrocarSenha, entrada.Valor.Etapa);
        Assert.Equal(EtapaLogin.Ok, troca.Valor.Etapa);
    }

    private sealed class Relogio : TimeProvider
    {
        public DateTimeOffset Agora { get; set; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Agora;
    }
}
