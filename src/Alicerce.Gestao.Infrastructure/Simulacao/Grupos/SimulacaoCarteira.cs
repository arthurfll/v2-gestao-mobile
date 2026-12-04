using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Contratos.Carteira;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Application.Contratos.Relatorio;
using Alicerce.Gestao.Infrastructure.Contratos.Carteira;
using Alicerce.Gestao.Infrastructure.Simulacao.Contratos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Grupos;

internal static class SimulacaoCarteira
{
    public static IServiceCollection AddSimulacaoCarteira(this IServiceCollection servicos) => servicos
        .AddSingleton<ILeitorDoPainelDeContratos, PainelDeContratosSimulado>()
        .AddSingleton<ILeitorDoMapaDoCeara, MapaDoCearaEmbutido>()
        .AddSingleton<AcompanhamentoSimulado>()
        .AddSingleton<ILeitorDoRelatorioDeMedicoes, RelatorioSimulado>()
        .AddSingleton<ILeitorDoAcompanhamento>(p => p.GetRequiredService<AcompanhamentoSimulado>())
        .AddSingleton<ILeitorDeDocumentosDaMedicao>(p => p.GetRequiredService<AcompanhamentoSimulado>())
        .AddSingleton<ILeitorDaAtualizacaoDoErp>(p => p.GetRequiredService<AcompanhamentoSimulado>())
        .AddSingleton<IPedidoDeAtualizacaoDoErp>(p => p.GetRequiredService<AcompanhamentoSimulado>());
}
