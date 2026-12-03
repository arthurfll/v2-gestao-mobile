using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Autenticacao;

public sealed class TrocarSenha(IAutenticacao autenticacao, SessaoAtual sessao)
{
    public async Task<Resultado<Usuario>> ExecutarAsync(string atual, string nova, CancellationToken cancelamento)
    {
        var resultado = await autenticacao.TrocarSenhaAsync(atual, nova, cancelamento);
        if (resultado.Sucesso)
        {
            sessao.Definir(resultado.Valor);
        }

        return resultado;
    }
}
