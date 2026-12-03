using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Registros;

public static class RegistroDeContasAPagar
{
    // Os ViewModels deste grupo entram na navegação junto com as páginas; sem elas, abrir a rota falharia
    // (situação em docs/telas).
    public static IServiceCollection AddTelasContasAPagar(this IServiceCollection servicos) => servicos;
}
