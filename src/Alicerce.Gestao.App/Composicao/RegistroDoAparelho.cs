using Alicerce.Gestao.App.Autenticacao;
using Alicerce.Gestao.App.Financeiro;
using Alicerce.Gestao.App.Lancamentos;
using Alicerce.Gestao.App.Navegacao;
using Alicerce.Gestao.App.Plataforma;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Lancamentos.Estoques;
using Alicerce.Gestao.Presentation.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.App.Composicao;

public static class RegistroDoAparelho
{
    public static IServiceCollection AddAparelho(this IServiceCollection servicos) => servicos
        .AddSingleton<IArmazenamentoDeToken, ArmazenamentoSeguroDeToken>()
        .AddSingleton<INavegacao, NavegacaoMaui>()
        .AddPagina<InicializacaoPage>()
        .AddPagina<EntradaPage>()
        .AddPagina<TrocaDeSenhaPage>()
        .AddPagina<PrincipalPage>()
        .AddSingleton<IDialogos, DialogosMaui>()
        .AddSingleton<IConsultaNoSuite, ConsultaNoSuiteMaui>()
        .AddVisao<SaldoViewModel, SaldoView>()
        .AddVisao<FolhaViewModel, FolhaView>()
        .AddVisao<EstoqueViewModel, EstoqueView>()
        .AddVisoesTesouraria()
        .AddVisoesContasAPagar()
        .AddVisoesFluxoDeCaixa()
        .AddVisoesCarteira()
        .AddVisoesCadastros()
        .AddVisoesResultado()
        .AddVisoesCompras()
        .AddVisoesAdministracao()
        .AddVisoesInicio();

    // A fábrica deixa a navegação criar a página só quando precisa, sem conhecer o contêiner.
    private static IServiceCollection AddPagina<TPagina>(this IServiceCollection servicos)
        where TPagina : class => servicos
        .AddTransient<TPagina>()
        .AddSingleton<Func<TPagina>>(provedor => provedor.GetRequiredService<TPagina>);
}
