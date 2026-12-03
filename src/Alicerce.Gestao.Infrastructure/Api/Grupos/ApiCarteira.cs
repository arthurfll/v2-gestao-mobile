using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Contratos.Carteira;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Contratos.Carteira;
using Alicerce.Gestao.Infrastructure.Contratos.Painel;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiCarteira
{
    public static IServiceCollection AddApiCarteira(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDoPainelDeContratos, PainelDeContratosNaoIntegrado>()
        .AddSingleton<ILeitorDoMapaDoCeara, MapaDoCearaEmbutido>()
        .AddTransient<ILeitorDoAcompanhamento, AcompanhamentoNaoIntegrado>()
        .AddTransient<ILeitorDeDocumentosDaMedicao, AcompanhamentoNaoIntegrado>()
        .AddTransient<ILeitorDaAtualizacaoDoErp, AcompanhamentoNaoIntegrado>()
        .AddTransient<IPedidoDeAtualizacaoDoErp, AcompanhamentoNaoIntegrado>();
}
