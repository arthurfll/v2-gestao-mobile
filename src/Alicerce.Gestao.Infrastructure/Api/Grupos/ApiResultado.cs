using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Infrastructure.Contratos.ResultadoDasObras;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiResultado
{
    public static IServiceCollection AddApiResultado(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDoResultado, ResultadoApi>();
}
