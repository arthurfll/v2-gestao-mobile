using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Api.Grupos;

internal static class ApiSaldo
{
    public static IServiceCollection AddApiSaldo(this IServiceCollection servicos) => servicos
        .AddTransient<ILeitorDeSaldo, SaldoApi>()
        .AddTransient<IGravadorDeSaldo, SaldoApi>()
        .AddTransient<ICadastroDeContasBancarias, SaldoApi>();
}
