using Alicerce.Gestao.Application.Autenticacao;

namespace Alicerce.Gestao.App.Plataforma;

/// <summary>Único lugar onde o token fica gravado: o armazenamento seguro do sistema.</summary>
public sealed class ArmazenamentoSeguroDeToken : IArmazenamentoDeToken
{
    private const string Chave = "sessao";

    public Task<string?> ObterAsync() => SecureStorage.Default.GetAsync(Chave);

    public Task GravarAsync(string token) => SecureStorage.Default.SetAsync(Chave, token);

    public Task ApagarAsync()
    {
        SecureStorage.Default.Remove(Chave);
        return Task.CompletedTask;
    }
}
