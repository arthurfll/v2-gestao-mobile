using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Grupos;

internal static class SimulacaoContasAPagar
{
    public static IServiceCollection AddSimulacaoContasAPagar(this IServiceCollection servicos) => servicos
        .AddSingleton<ILeitorDasContasAPagar, ContasAPagarSimuladas>();
}
