using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Autenticacao;

public sealed class TrocarSenha(IAutenticacao autenticacao, IArmazenamentoDeToken armazenamento, SessaoAtual sessao)
{
    public async Task<Resultado<Usuario>> ExecutarAsync(string atual, string nova, CancellationToken cancelamento)
    {
        var resultado = await autenticacao.TrocarSenhaAsync(atual, nova, cancelamento);
        if (resultado.Sucesso)
        {
            sessao.Definir(resultado.Valor);
        }
        else if (resultado.Falha!.Tipo == TipoDeFalha.NaoAutenticado)
        {
            // O servidor responde 401 tanto para senha atual errada quanto para sessão vencida.
            var estado = await autenticacao.ObterUsuarioAsync(cancelamento);
            if (estado.Falha?.Tipo == TipoDeFalha.NaoAutenticado)
            {
                await armazenamento.ApagarAsync();
                sessao.Definir(null);
            }
        }

        return resultado;
    }
}
