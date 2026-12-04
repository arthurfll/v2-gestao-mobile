using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Infrastructure.Simulacao.Contratos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Grupos;

internal static class SimulacaoResultado
{
    public static IServiceCollection AddSimulacaoResultado(this IServiceCollection servicos) => servicos
        .AddSingleton<ILeitorDoResultado, ResultadoSimulado>();
}
