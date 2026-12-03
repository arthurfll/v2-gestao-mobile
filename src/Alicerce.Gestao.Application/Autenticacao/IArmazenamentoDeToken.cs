namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>Porta para o armazenamento seguro do aparelho.</summary>
public interface IArmazenamentoDeToken
{
    Task<string?> ObterAsync();

    Task GravarAsync(string token);

    Task ApagarAsync();
}
