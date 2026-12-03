using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Infrastructure.Simulacao.Grupos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

public static class RegistroDaSimulacao
{
    public static IServiceCollection AddSimulacao(this IServiceCollection servicos) => servicos
        .AddSingleton(TimeProvider.System)
        .AddSingleton<IAutenticacao, AutenticacaoSimulada>()
        .AddSingleton<ILeitorDoPainelInicial, PainelInicialSimulado>()
        .AddSingleton<ILeitorDaFolha, FolhaSimulada>()
        .AddEstoqueSimulado()
        .AddSimulacaoTesouraria()
        .AddSimulacaoContasAPagar()
        .AddSimulacaoCarteira()
        .AddSimulacaoCadastros()
        .AddSimulacaoResultado()
        .AddSimulacaoCompras()
        .AddSimulacaoAdministracao()
        .AddSimulacaoInicio()
        .AddSaldoSimulado();

    private static IServiceCollection AddEstoqueSimulado(this IServiceCollection servicos) => servicos
        .AddSingleton<EstoqueSimulado>()
        .AddSingleton<ILeitorDeEstoque>(p => p.GetRequiredService<EstoqueSimulado>())
        .AddSingleton<IGravadorDeEstoque>(p => p.GetRequiredService<EstoqueSimulado>());

    // Uma só instância atende as três portas: o que se grava aparece na leitura.
    private static IServiceCollection AddSaldoSimulado(this IServiceCollection servicos) => servicos
        .AddSingleton<SaldoSimulado>()
        .AddSingleton<ILeitorDeSaldo>(p => p.GetRequiredService<SaldoSimulado>())
        .AddSingleton<IGravadorDeSaldo>(p => p.GetRequiredService<SaldoSimulado>())
        .AddSingleton<ICadastroDeContasBancarias>(p => p.GetRequiredService<SaldoSimulado>());
}
