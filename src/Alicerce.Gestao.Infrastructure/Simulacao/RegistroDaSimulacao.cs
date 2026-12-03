using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

public static class RegistroDaSimulacao
{
    public static IServiceCollection AddSimulacao(this IServiceCollection servicos) => servicos
        .AddSingleton(TimeProvider.System)
        .AddSingleton<IAutenticacao, AutenticacaoSimulada>()
        .AddSingleton<ILeitorDoPainelInicial, PainelInicialSimulado>()
        .AddSingleton<ILeitorDaFolha, FolhaSimulada>()
        .AddSaldoSimulado();

    // Uma só instância atende as três portas: o que se grava aparece na leitura.
    private static IServiceCollection AddSaldoSimulado(this IServiceCollection servicos) => servicos
        .AddSingleton<SaldoSimulado>()
        .AddSingleton<ILeitorDeSaldo>(p => p.GetRequiredService<SaldoSimulado>())
        .AddSingleton<IGravadorDeSaldo>(p => p.GetRequiredService<SaldoSimulado>())
        .AddSingleton<ICadastroDeContasBancarias>(p => p.GetRequiredService<SaldoSimulado>());
}
