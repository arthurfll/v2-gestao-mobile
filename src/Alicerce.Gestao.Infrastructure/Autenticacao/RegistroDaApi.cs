using System.Net;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Api.Grupos;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Autenticacao;

public static class RegistroDaApi
{
    public static IServiceCollection AddApi(this IServiceCollection servicos, OpcoesDaApi opcoes)
    {
        servicos.AddSingleton(opcoes);
        servicos.AddSingleton(TimeProvider.System);
        servicos.AddTransient<SessaoHttpHandler>();
        servicos.AddTransient<SomenteLeituraHandler>();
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
            .AddHttpMessageHandler<SomenteLeituraHandler>()
            .AddHttpMessageHandler<SessaoHttpHandler>();
        servicos.AddTransient<IAutenticacao, AutenticacaoApi>();
        return servicos
            .AddApiSaldo()
            .AddApiEstoque()
            .AddApiTesouraria()
            .AddApiFolha()
            .AddApiFluxoDeCaixa()
            .AddApiContasAPagar()
            .AddApiCarteira()
            .AddApiCadastros()
            .AddApiResultado()
            .AddApiCompras()
            .AddApiAdministracao()
            .AddApiInicio();
    }
}
