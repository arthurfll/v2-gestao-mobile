using Alicerce.Gestao.Application.Contratos.AReceber;

namespace Alicerce.Gestao.Presentation.Tests;

internal sealed class SuiteFalso : IConsultaNoSuite
{
    public (string Protocolo, Uri Endereco)? Aberto { get; private set; }

    public Task<bool> AbrirAsync(string protocolo, Uri endereco)
    {
        Aberto = (protocolo, endereco);
        return Task.FromResult(true);
    }
}
