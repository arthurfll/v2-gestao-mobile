using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Autenticacao;

public sealed class Entrar(IAutenticacao autenticacao, SessaoAtual sessao)
{
    public async Task<Resultado<Usuario>> ExecutarAsync(string email, string senha, CancellationToken cancelamento)
    {
        var resultado = await autenticacao.EntrarAsync(email.Trim(), senha, cancelamento);
        if (resultado.Sucesso)
        {
            sessao.Definir(resultado.Valor);
        }

        return resultado;
    }
}
