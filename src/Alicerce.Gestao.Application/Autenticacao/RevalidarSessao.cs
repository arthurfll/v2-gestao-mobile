using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>
/// Confere de novo o acesso de quem já está dentro: o app pode passar dias em segundo plano com o menu
/// desatualizado. Falha de rede ou do servidor não desloga ninguém.
/// </summary>
public sealed class RevalidarSessao(IAutenticacao autenticacao, IArmazenamentoDeToken armazenamento, SessaoAtual sessao)
{
    /// <param name="confirmarMudanca">
    /// Perguntado antes de aplicar um acesso diferente do atual, que remonta o menu. Falso adia.
    /// </param>
    public async Task ExecutarAsync(Func<Task<bool>> confirmarMudanca, CancellationToken cancelamento)
    {
        var antes = sessao.Usuario;
        var token = await armazenamento.ObterAsync();
        if (antes is null || token is null)
        {
            return;
        }

        var resultado = await autenticacao.ObterUsuarioAsync(cancelamento);

        // Saiu ou entrou de novo enquanto a resposta vinha: ela não fala da sessão de agora.
        if (!ReferenceEquals(sessao.Usuario, antes))
        {
            return;
        }

        if (!resultado.Sucesso)
        {
            if (resultado.Falha!.Tipo == TipoDeFalha.NaoAutenticado)
            {
                await armazenamento.ApagarAsync();
                sessao.Definir(null);
            }

            return;
        }

        if (resultado.Valor.Impressao != antes.Impressao && await confirmarMudanca())
        {
            sessao.Definir(resultado.Valor);
        }
    }
}
