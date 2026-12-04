using System.Reflection;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;
#if DEBUG
using Alicerce.Gestao.Infrastructure.Simulacao;
#endif

namespace Alicerce.Gestao.App.Composicao;

/// <summary>Escolhe entre a API (endereço dado na compilação) e o modo simulado, só em Debug.</summary>
public static class FonteDeDados
{
    public static IServiceCollection AddFonteDeDados(this IServiceCollection servicos)
    {
        var endereco = typeof(FonteDeDados).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "ApiUrl")?.Value;

#if DEBUG
        if (string.IsNullOrWhiteSpace(endereco))
        {
            var contas = string.Join('\n', ContasSimuladas.Todas.Select(c => $"• {c.Usuario.Email}: {c.Descricao}"));
            return servicos
                .AddSimulacao()
                .AddSingleton(new AvisoDeAmbiente(
                    "Modo demonstração: dados fictícios, sem conexão com o servidor.\n\n"
                    + $"Senha de todas as contas: {ContasSimuladas.Senha}\n{contas}"));
        }

        const bool permitirHttpLocal = true;
        const bool testeEmDebug = true;
#else
        const bool permitirHttpLocal = false;
        const bool testeEmDebug = false;
#endif

        var agente = $"AlicerceGestao/{AppInfo.VersionString} ({DeviceInfo.Platform} {DeviceInfo.VersionString})";
        return servicos
            .AddApi(new OpcoesDaApi(new Uri(endereco!), agente, permitirHttpLocal, testeEmDebug))
            .AddSingleton(new AvisoDeAmbiente(null));
    }
}
