using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiEstoque
{
    public static IServiceCollection AddApiEstoque(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDeEstoque, EstoqueApi>()
        .AddTransient<IGravadorDeEstoque, EstoqueApi>();
}
