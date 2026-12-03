using System.Net;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Api.Grupos;
using Alicerce.Gestao.Infrastructure.Financeiro;
using Alicerce.Gestao.Infrastructure.Inicio;
using Alicerce.Gestao.Infrastructure.Lancamentos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Autenticacao;

public static class RegistroDaApi
{
    public static IServiceCollection AddApi(this IServiceCollection servicos, OpcoesDaApi opcoes)
    {
        servicos.AddSingleton(opcoes);
        servicos.AddSingleton(TimeProvider.System);
        servicos.AddTransient<SessaoHttpHandler>();
        servicos.AddHttpClient<ClienteApi>(http =>
            {
                http.BaseAddress = opcoes.Endereco;
                http.Timeout = TimeSpan.FromSeconds(60);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                UseCookies = false,
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.All,
            })
            .AddHttpMessageHandler<SessaoHttpHandler>();
        servicos.AddTransient<IAutenticacao, AutenticacaoApi>();
        servicos.AddTransient<ILeitorDoPainelInicial, PainelInicialNaoIntegrado>();
        servicos.AddTransient<ILeitorDaFolha, FolhaNaoIntegrada>();
        servicos.AddTransient<ILeitorDoFluxoDeCaixa, FluxoDeCaixaNaoIntegrado>();
        servicos.AddTransient<ILeitorDeEstoque, EstoqueNaoIntegrado>();
        servicos.AddTransient<IGravadorDeEstoque, EstoqueNaoIntegrado>();
        servicos.AddTransient<ILeitorDeSaldo, SaldoNaoIntegrado>();
        servicos.AddTransient<IGravadorDeSaldo, SaldoNaoIntegrado>();
        servicos.AddTransient<ICadastroDeContasBancarias, SaldoNaoIntegrado>();
        return servicos
            .AddApiTesouraria()
            .AddApiContasAPagar()
            .AddApiCarteira()
            .AddApiCadastros()
            .AddApiResultado()
            .AddApiCompras()
            .AddApiAdministracao()
            .AddApiInicio();
    }
}
