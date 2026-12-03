using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Application.Autenticacao;

public sealed class RestaurarSessao(IAutenticacao autenticacao, IArmazenamentoDeToken armazenamento, SessaoAtual sessao)
{
    /// <summary>
    /// Devolve a falha somente quando não deu para saber se a sessão vale (rede, servidor): o token é
    /// mantido para uma nova tentativa. Sem token ou com sessão recusada, a sessão fica vazia.
    /// </summary>
    public async Task<Falha?> ExecutarAsync(CancellationToken cancelamento)
    {
        if (await armazenamento.ObterAsync() is null)
        {
            sessao.Definir(null);
            return null;
        }

        var resultado = await autenticacao.ObterUsuarioAsync(cancelamento);
        if (resultado.Sucesso)
        {
            sessao.Definir(resultado.Valor);
            return null;
        }

        if (resultado.Falha!.Tipo is TipoDeFalha.NaoAutenticado)
        {
            await armazenamento.ApagarAsync();
            sessao.Definir(null);
            return null;
        }

        return resultado.Falha;
    }
}
