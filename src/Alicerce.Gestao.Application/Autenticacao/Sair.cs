namespace Alicerce.Gestao.Application.Autenticacao;

public sealed class Sair(IAutenticacao autenticacao, IArmazenamentoDeToken armazenamento, SessaoAtual sessao)
{
    /// <summary>O aparelho esquece a sessão mesmo que o servidor não responda.</summary>
    public async Task ExecutarAsync(CancellationToken cancelamento)
    {
        try
        {
            await autenticacao.SairAsync(cancelamento);
        }
        finally
        {
            await armazenamento.ApagarAsync();
            sessao.Definir(null);
        }
    }
}
