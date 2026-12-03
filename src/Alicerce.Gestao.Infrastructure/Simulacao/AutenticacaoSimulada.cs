using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>
/// Faz o papel do servidor sem rede, com as mensagens e regras de backend/app/rotas/auth.py. As senhas
/// trocadas valem até o app fechar.
/// </summary>
public sealed class AutenticacaoSimulada(IArmazenamentoDeToken armazenamento, TimeProvider relogio) : IAutenticacao
{
    private const string Prefixo = "simulado:";
    private const int MaximoDeTentativas = 5;
    private static readonly TimeSpan Bloqueio = TimeSpan.FromMinutes(15);

    private readonly Dictionary<string, Estado> _contas = ContasSimuladas.Todas.ToDictionary(
        c => c.Usuario.Email, c => new Estado(c.Usuario), StringComparer.OrdinalIgnoreCase);

    public async Task<Resultado<Usuario>> EntrarAsync(string email, string senha, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        if (!_contas.TryGetValue(email.Trim(), out var conta))
        {
            return Invalido();
        }

        var agora = relogio.GetUtcNow();
        if (conta.BloqueadaAte > agora)
        {
            var minutos = (int)(conta.BloqueadaAte - agora).TotalMinutes + 1;
            return Resultado<Usuario>.Erro(
                TipoDeFalha.Bloqueado, $"Acesso bloqueado por excesso de tentativas. Tente em {minutos} min.");
        }

        if (senha != conta.Senha)
        {
            if (++conta.Tentativas >= MaximoDeTentativas)
            {
                conta.Tentativas = 0;
                conta.BloqueadaAte = agora + Bloqueio;
            }

            return Invalido();
        }

        conta.Tentativas = 0;
        await armazenamento.GravarAsync(Prefixo + conta.Usuario.Email);
        return Resultado<Usuario>.Ok(conta.Usuario);
    }

    public async Task<Resultado<Usuario>> ObterUsuarioAsync(CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        var conta = await ContaDaSessaoAsync();
        return conta is null ? SemSessao() : Resultado<Usuario>.Ok(conta.Usuario);
    }

    public async Task<Resultado<Usuario>> TrocarSenhaAsync(string atual, string nova, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        var conta = await ContaDaSessaoAsync();
        if (conta is null)
        {
            return SemSessao();
        }

        // Mesma ordem de verificação do servidor (politica_login.py e auth.py).
        if (nova.Length < 12)
        {
            return Recusada("A senha precisa ter pelo menos 12 caracteres.");
        }

        if (!nova.Any(char.IsUpper) || !nova.Any(char.IsLower) || !nova.Any(char.IsDigit))
        {
            return Recusada("Use letras maiúsculas, minúsculas e números.");
        }

        if (nova == atual)
        {
            return Recusada("A nova senha precisa ser diferente da atual.");
        }

        if (atual != conta.Senha)
        {
            return Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Senha atual incorreta.");
        }

        conta.Senha = nova;
        conta.Usuario = conta.Usuario with { Etapa = EtapaLogin.Ok };
        return Resultado<Usuario>.Ok(conta.Usuario);
    }

    public async Task SairAsync(CancellationToken cancelamento) => await armazenamento.ApagarAsync();

    private async Task<Estado?> ContaDaSessaoAsync()
    {
        var token = await armazenamento.ObterAsync();
        return token is not null && token.StartsWith(Prefixo, StringComparison.Ordinal)
            ? _contas.GetValueOrDefault(token[Prefixo.Length..])
            : null;
    }

    private static Resultado<Usuario> Invalido() =>
        Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "E-mail ou senha incorretos.");

    private static Resultado<Usuario> SemSessao() =>
        Resultado<Usuario>.Erro(TipoDeFalha.NaoAutenticado, "Sessão expirada");

    private static Resultado<Usuario> Recusada(string mensagem) =>
        Resultado<Usuario>.Erro(TipoDeFalha.DadosInvalidos, mensagem);

    private sealed class Estado(Usuario usuario)
    {
        public Usuario Usuario { get; set; } = usuario;

        public string Senha { get; set; } = ContasSimuladas.Senha;

        public int Tentativas { get; set; }

        public DateTimeOffset BloqueadaAte { get; set; }
    }
}
