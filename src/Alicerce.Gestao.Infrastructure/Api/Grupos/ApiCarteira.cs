using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Contratos.Carteira;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Application.Contratos.Relatorio;
using Alicerce.Gestao.Infrastructure.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Contratos.Carteira;
using Alicerce.Gestao.Infrastructure.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Contratos.Relatorio;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiCarteira
{
    public static IServiceCollection AddApiCarteira(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDoPainelDeContratos, PainelDeContratosApi>()
        .AddSingleton<ILeitorDoMapaDoCeara, MapaDoCearaEmbutido>()
        .AddTransient<ILeitorDoAcompanhamento, AcompanhamentoApi>()
        .AddTransient<ILeitorDeDocumentosDaMedicao, AcompanhamentoApi>()
        .AddTransient<ILeitorDaAtualizacaoDoErp, AtualizacaoDoErpApi>()
        .AddTransient<IPedidoDeAtualizacaoDoErp, AtualizacaoDoErpApi>()
        .AddTransient<ILeitorDoRelatorioDeMedicoes, RelatorioDeMedicoesApi>();
}
