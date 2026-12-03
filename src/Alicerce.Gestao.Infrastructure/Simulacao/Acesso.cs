using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>As recusas que o servidor faria antes de responder uma rota.</summary>
internal static class Acesso
{
    public static Falha? Recusa(this SessaoAtual sessao, string tela, NivelAcesso nivel = NivelAcesso.Ver) => sessao.Usuario switch
    {
        null => new Falha(TipoDeFalha.NaoAutenticado, "Sessão encerrada. Entre novamente."),
        var u when !u.Pode(tela, nivel) => new Falha(TipoDeFalha.SemPermissao, "Você não tem permissão para isto."),
        _ => null,
    };

    public static Task<Resultado<T>> Responder<T>(this SessaoAtual sessao, string tela, Func<T> dados, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(sessao.Recusa(tela) is { } falha ? Resultado<T>.Erro(falha) : Resultado<T>.Ok(dados()));
    }
}
