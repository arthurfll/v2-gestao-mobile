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
        var endereco = Propriedade("ApiUrl");

#if DEBUG
        if (string.IsNullOrWhiteSpace(endereco))
        {
            var contas = string.Join('\n', ContasSimuladas.Todas.Select(c => $"• {c.Usuario.Email}: {c.Descricao}"));
            return servicos
                .AddSimulacao()
                .AddSingleton(new AvisoDeAmbiente(
                    "Modo demonstração: dados fictícios, sem conexão com o servidor.\n\n"
                    + $"Senha de todas as contas: {ContasSimuladas.Senha}\n{contas}",
                    DadosFicticios: true));
        }

        const bool permitirHttpLocal = true;
        const bool testeEmDebug = true;
#else
        const bool permitirHttpLocal = false;
        const bool testeEmDebug = false;
#endif

        var agente = $"AlicerceGestao/{AppInfo.VersionString} ({DeviceInfo.Platform} {DeviceInfo.VersionString})";
        // Pedido do responsável (04/12/2026): o app começa somente leitura (docs/adr/0008).
        var somenteLeitura = !string.Equals(Propriedade("PermitirEscrita"), "true", StringComparison.OrdinalIgnoreCase);
        var opcoes = new OpcoesDaApi(new Uri(endereco!), agente, permitirHttpLocal, testeEmDebug, somenteLeitura);
        return servicos
            .AddApi(opcoes)
            .AddSingleton(new AvisoDeAmbiente(
                opcoes.SomenteLeitura ? "Versão somente consulta: para lançar ou alterar dados, use o site." : null));
    }

    private static string? Propriedade(string nome) => typeof(FonteDeDados).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(a => a.Key == nome)?.Value;
}
