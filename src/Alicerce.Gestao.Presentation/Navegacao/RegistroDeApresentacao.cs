using Alicerce.Gestao.Presentation.Autenticacao;
using Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Lancamentos.Saldos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Navegacao;

public static class RegistroDeApresentacao
{
    public static IServiceCollection AddApresentacao(this IServiceCollection servicos) => servicos
        .AddSingleton<CoordenadorDeRaiz>()
        .AddTransient<InicializacaoViewModel>()
        .AddTransient<EntradaViewModel>()
        .AddTransient<TrocaDeSenhaViewModel>()
        .AddTransient<PrincipalViewModel>()
        .AddTelaDeSaldo()
        .AddTelaDaFolha();
}
