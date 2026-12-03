using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>Porta para a autenticação. A implementação cuida do token; quem usa só vê o usuário.</summary>
public interface IAutenticacao
{
    Task<Resultado<Usuario>> EntrarAsync(string email, string senha, CancellationToken cancelamento);

    Task<Resultado<Usuario>> ObterUsuarioAsync(CancellationToken cancelamento);

    Task<Resultado<Usuario>> TrocarSenhaAsync(string atual, string nova, CancellationToken cancelamento);

    Task SairAsync(CancellationToken cancelamento);
}
