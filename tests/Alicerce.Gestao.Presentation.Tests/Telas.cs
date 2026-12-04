using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Navegacao;
using Alicerce.Gestao.Infrastructure.Simulacao;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Tests;

internal static class Telas
{
    /// <summary>A composição do modo simulado, sem o aparelho.</summary>
    public static PrincipalViewModel Principal(
        string email, bool semNumeros = false, DialogosFalsos? dialogos = null, SuiteFalso? suite = null,
        AvisoDeAmbiente? aviso = null)
    {
        var servicos = new ServiceCollection()
            .AddSimulacao()
            .AddMenu()
            .AddApresentacao()
            .AddSingleton(new CacheDeConsultas())
            .AddSingleton<SessaoAtual>()
            .AddSingleton<IArmazenamentoDeToken, ArmazenamentoEmMemoria>()
            .AddSingleton<IDialogos>(dialogos ?? new DialogosFalsos())
            .AddSingleton(aviso ?? new AvisoDeAmbiente("teste", DadosFicticios: true))
            .AddSingleton<IConsultaNoSuite>(suite ?? new SuiteFalso())
            .AddTransient<Sair>()
            .AddTransient<RevalidarSessao>();
        if (semNumeros)
        {
            servicos.AddSingleton<ILeitorDoPainelInicial, PainelSemNumeros>();
        }

        var provedor = servicos.BuildServiceProvider();
        provedor.GetRequiredService<SessaoAtual>()
            .Definir(ContasSimuladas.Todas.Single(c => c.Usuario.Email == email).Usuario);
        return provedor.GetRequiredService<PrincipalViewModel>();
    }
}
