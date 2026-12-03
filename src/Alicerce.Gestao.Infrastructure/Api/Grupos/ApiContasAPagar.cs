using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiContasAPagar
{
    public static IServiceCollection AddApiContasAPagar(this IServiceCollection servicos) => servicos
        .AddSingleton<ILeitorDasContasAPagar, ContasAPagarNaoIntegradas>();
}
