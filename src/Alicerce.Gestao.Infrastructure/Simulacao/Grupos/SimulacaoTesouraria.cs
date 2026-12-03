using Alicerce.Gestao.Application.Financeiro;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Grupos;

internal static class SimulacaoTesouraria
{
    public static IServiceCollection AddSimulacaoTesouraria(this IServiceCollection servicos) => servicos
        .AddSingleton<ILeitorDaTesouraria, TesourariaSimulada>()
        .AddSingleton<ILeitorDoFluxoDeCaixa, FluxoDeCaixaSimulado>();
}
