using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Application.Navegacao;

public static class RegistroDeMenu
{
    public static IServiceCollection AddMenu(this IServiceCollection servicos) => servicos
        .AddSingleton<MontadorDeMenu>()
        .AddSingleton<IModuloDeMenu, ModuloInicio>()
        .AddSingleton<IModuloDeMenu, ModuloFinanceiro>()
        .AddSingleton<IModuloDeMenu, ModuloContratos>()
        .AddSingleton<IModuloDeMenu, ModuloCompras>()
        .AddSingleton<IModuloDeMenu, ModuloConferencia>()
        .AddSingleton<IModuloDeMenu, ModuloLancamentos>()
        .AddSingleton<IModuloDeMenu, ModuloAdministracao>();
}
