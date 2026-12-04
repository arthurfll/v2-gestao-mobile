using Alicerce.Gestao.Application.Autenticacao;

namespace Alicerce.Gestao.App.Plataforma;

/// <summary>Único lugar onde o token fica gravado: o armazenamento seguro do sistema.</summary>
public sealed class ArmazenamentoSeguroDeToken : IArmazenamentoDeToken
{
    private const string Chave = "sessao";

    // Só enquanto o app está aberto, para quando o aparelho se recusa a gravar. Nunca há alternativa em disco.
    private string? _soNaMemoria;

    public async Task<string?> ObterAsync()
    {
        try
        {
            return _soNaMemoria ?? await SecureStorage.Default.GetAsync(Chave);
        }
        catch (Exception)
        {
            // No Android a chave de cifragem pode se perder: a entrada ilegível sai e vale como "sem sessão".
            Remover();
            return null;
        }
    }

    public async Task GravarAsync(string token)
    {
        try
        {
            await SecureStorage.Default.SetAsync(Chave, token);
            _soNaMemoria = null;
        }
        catch (Exception)
        {
            Remover();
            _soNaMemoria = token;
        }
    }

    public Task ApagarAsync()
    {
        _soNaMemoria = null;
        Remover();
        return Task.CompletedTask;
    }

    private static void Remover()
    {
        try
        {
            SecureStorage.Default.Remove(Chave);
        }
        catch (Exception)
        {
            // Sem como apagar não há o que fazer; o valor nunca é registrado.
        }
    }
}
