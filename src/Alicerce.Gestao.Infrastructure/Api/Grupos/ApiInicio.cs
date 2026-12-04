using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Infrastructure.Inicio;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiInicio
{
    public static IServiceCollection AddApiInicio(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDosNumerosDoInicio, NumerosDoInicioApi>()
        .AddTransient<ILeitorDoPainelInicial, PainelInicialComposto>();
}
