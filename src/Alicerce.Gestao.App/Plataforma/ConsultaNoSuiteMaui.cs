using Alicerce.Gestao.Application.Contratos.AReceber;

namespace Alicerce.Gestao.App.Plataforma;

/// <summary>Copia o número do processo e abre a consulta do Suite no navegador do aparelho.</summary>
public sealed class ConsultaNoSuiteMaui : IConsultaNoSuite
{
    public Task<bool> AbrirAsync(string protocolo, Uri endereco) => MainThread.InvokeOnMainThreadAsync(async () =>
    {
        await Clipboard.Default.SetTextAsync(protocolo);
        return await Launcher.Default.TryOpenAsync(endereco);
    });
}
