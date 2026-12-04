using Alicerce.Gestao.Application.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Application.Autenticacao;

public static class RegistroDeAutenticacao
{
    public static IServiceCollection AddAutenticacao(this IServiceCollection servicos) => servicos
        .AddSingleton<CacheDeConsultas>()
        .AddSingleton<SessaoAtual>()
        .AddSingleton<IExpiracaoDeSessao>(s => s.GetRequiredService<SessaoAtual>())
        .AddSingleton<IAcessoRecusado>(s => s.GetRequiredService<SessaoAtual>())
        .AddTransient<RevalidarSessao>()
        .AddTransient<Entrar>()
        .AddTransient<TrocarSenha>()
        .AddTransient<Sair>()
        .AddTransient<RestaurarSessao>();
}
