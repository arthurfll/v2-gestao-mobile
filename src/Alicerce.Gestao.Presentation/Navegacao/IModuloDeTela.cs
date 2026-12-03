using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>Uma tela portada: a área nova entra registrando o módulo, sem mexer na navegação.</summary>
public interface IModuloDeTela
{
    string Rota { get; }

    TelaViewModel Criar(Usuario usuario);
}
