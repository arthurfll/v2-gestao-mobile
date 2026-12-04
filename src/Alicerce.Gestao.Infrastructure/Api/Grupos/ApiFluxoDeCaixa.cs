using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Infrastructure.Financeiro.FluxoDeCaixa;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiFluxoDeCaixa
{
    public static IServiceCollection AddApiFluxoDeCaixa(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDoFluxoDeCaixa, FluxoDeCaixaApi>();
}
