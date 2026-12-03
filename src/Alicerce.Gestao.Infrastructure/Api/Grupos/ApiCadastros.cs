using Alicerce.Gestao.Application.Lancamentos.Contratos;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Application.Lancamentos.Obras;
using Alicerce.Gestao.Infrastructure.Lancamentos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiCadastros
{
    public static IServiceCollection AddApiCadastros(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDeApoioDeMedicoes, MedicoesNaoIntegradas>()
        .AddTransient<ILeitorDeMedicoes, MedicoesNaoIntegradas>()
        .AddTransient<ICalculadoraDeRetencao, MedicoesNaoIntegradas>()
        .AddTransient<IGravadorDeMedicao, MedicoesNaoIntegradas>()
        .AddTransient<IIgnoradorDeObraDoRobo, MedicoesNaoIntegradas>()
        .AddTransient<IConferenciaDaMigracao, ConferenciaNaoIntegrada>()
        .AddTransient<IGravadorDeObra, ObrasNaoIntegradas>()
        .AddTransient<ILeitorDeCentrosDeCusto, ObrasNaoIntegradas>()
        .AddTransient<ILeitorDeContratos, ContratosNaoIntegrados>()
        .AddTransient<IGravadorDeContrato, ContratosNaoIntegrados>()
        .AddTransient<IGravadorDeAditivo, ContratosNaoIntegrados>()
        .AddTransient<IGravadorDeVinculos, ContratosNaoIntegrados>();
}
