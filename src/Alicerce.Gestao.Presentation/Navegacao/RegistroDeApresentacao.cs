using Alicerce.Gestao.Presentation.Autenticacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Navegacao;

public static class RegistroDeApresentacao
{
    public static IServiceCollection AddApresentacao(this IServiceCollection servicos) => servicos
        .AddSingleton<CoordenadorDeRaiz>()
        .AddTransient<InicializacaoViewModel>()
        .AddTransient<EntradaViewModel>()
        .AddTransient<TrocaDeSenhaViewModel>()
        .AddTransient<PrincipalViewModel>();
}
