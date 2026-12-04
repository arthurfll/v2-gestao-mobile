using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Infrastructure.Financeiro.FolhaDePagamento;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiFolha
{
    public static IServiceCollection AddApiFolha(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDaFolha, FolhaApi>();
}
