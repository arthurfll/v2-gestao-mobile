using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiTesouraria
{
    public static IServiceCollection AddApiTesouraria(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDaTesouraria, TesourariaApi>();
}
