using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Tests;

internal sealed class AutenticacaoFalsa : IAutenticacao
{
    public Resultado<Usuario> Resposta { get; set; } = Resultado<Usuario>.Ok(Usuarios.Criar());

    public Resultado<Usuario>? RespostaDaTroca { get; set; }

    public bool FalharAoSair { get; set; }

    public int Consultas { get; private set; }

    public Task<Resultado<Usuario>> EntrarAsync(string email, string senha, CancellationToken cancelamento) =>
        Task.FromResult(Resposta);

    public Task<Resultado<Usuario>> ObterUsuarioAsync(CancellationToken cancelamento)
    {
        Consultas++;
        return Task.FromResult(Resposta);
    }

    public Task<Resultado<Usuario>> TrocarSenhaAsync(string atual, string nova, CancellationToken cancelamento) =>
        Task.FromResult(RespostaDaTroca ?? Resposta);

    public Task SairAsync(CancellationToken cancelamento) =>
        FalharAoSair ? Task.FromException(new HttpRequestException()) : Task.CompletedTask;
}
