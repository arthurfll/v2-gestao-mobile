using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Navegacao;

public sealed class ModuloDeTela(string rota, Func<Usuario, TelaViewModel> criar) : IModuloDeTela
{
    public string Rota { get; } = rota;

    public TelaViewModel Criar(Usuario usuario) => criar(usuario);
}
