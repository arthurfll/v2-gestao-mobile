using Alicerce.Gestao.Presentation.Autenticacao;
using Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Lancamentos.Estoques;
using Alicerce.Gestao.Presentation.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Registros;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Navegacao;

public static class RegistroDeApresentacao
{
    public static IServiceCollection AddApresentacao(this IServiceCollection servicos) => servicos
        .AddSingleton<CoordenadorDeRaiz>()
        .AddSingleton<RevalidacaoDeAcesso>()
        .AddTransient<InicializacaoViewModel>()
        .AddTransient<EntradaViewModel>()
        .AddTransient<TrocaDeSenhaViewModel>()
        .AddTransient<PrincipalViewModel>()
        .AddTelaDeSaldo()
        .AddTelaDaFolha()
        .AddTelaDeEstoque()
        .AddTelasTesouraria()
        .AddTelasContasAPagar()
        .AddTelasFluxoDeCaixa()
        .AddTelasCarteira()
        .AddTelasCadastros()
        .AddTelasResultado()
        .AddTelasCompras()
        .AddTelasAdministracao()
        .AddTelasInicio();
}
