using System.Net;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Inicio;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Infrastructure.Autenticacao;

public static class RegistroDaApi
{
    public static IServiceCollection AddApi(this IServiceCollection servicos, OpcoesDaApi opcoes)
    {
        servicos.AddSingleton(opcoes);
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
        return servicos;
    }
}
