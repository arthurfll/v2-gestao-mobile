using Alicerce.Gestao.Application.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Tests;

internal sealed class ArmazenamentoEmMemoria : IArmazenamentoDeToken
{
    public string? Token { get; set; }

    public Task<string?> ObterAsync() => Task.FromResult(Token);

    public Task GravarAsync(string token)
    {
        Token = token;
        return Task.CompletedTask;
    }

    public Task ApagarAsync()
    {
        Token = null;
        return Task.CompletedTask;
    }
}
