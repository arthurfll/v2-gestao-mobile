using Alicerce.Gestao.Application.Lancamentos.Contratos;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Application.Lancamentos.Obras;
using Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Grupos;

internal static class SimulacaoCadastros
{
    // Um só estado atende Medições, Obras e Contratos: o que se grava numa tela aparece nas outras.
    public static IServiceCollection AddSimulacaoCadastros(this IServiceCollection servicos) => servicos
        .AddSingleton<CadastrosEmMemoria>()
        .AddSingleton<MedicoesSimuladas>()
        .AddSingleton<ILeitorDeApoioDeMedicoes>(p => p.GetRequiredService<MedicoesSimuladas>())
        .AddSingleton<ILeitorDeMedicoes>(p => p.GetRequiredService<MedicoesSimuladas>())
        .AddSingleton<ICalculadoraDeRetencao>(p => p.GetRequiredService<MedicoesSimuladas>())
        .AddSingleton<IGravadorDeMedicao>(p => p.GetRequiredService<MedicoesSimuladas>())
        .AddSingleton<IIgnoradorDeObraDoRobo>(p => p.GetRequiredService<MedicoesSimuladas>())
        .AddSingleton<IConferenciaDaMigracao, ConferenciaSimulada>()
        .AddSingleton<ObrasSimuladas>()
        .AddSingleton<IGravadorDeObra>(p => p.GetRequiredService<ObrasSimuladas>())
        .AddSingleton<ILeitorDeCentrosDeCusto>(p => p.GetRequiredService<ObrasSimuladas>())
        .AddSingleton<ContratosSimulados>()
        .AddSingleton<ILeitorDeContratos>(p => p.GetRequiredService<ContratosSimulados>())
        .AddSingleton<IGravadorDeContrato>(p => p.GetRequiredService<ContratosSimulados>())
        .AddSingleton<IGravadorDeAditivo>(p => p.GetRequiredService<ContratosSimulados>())
        .AddSingleton<IGravadorDeVinculos>(p => p.GetRequiredService<ContratosSimulados>());
}
