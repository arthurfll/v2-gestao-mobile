using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Inicio;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

public static class RegistroDaSimulacao
{
    public static IServiceCollection AddSimulacao(this IServiceCollection servicos) => servicos
        .AddSingleton(TimeProvider.System)
        .AddSingleton<IAutenticacao, AutenticacaoSimulada>()
        .AddSingleton<ILeitorDoPainelInicial, PainelInicialSimulado>();
}
