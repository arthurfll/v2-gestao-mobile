using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Navegacao;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Infrastructure.Api;
using Alicerce.Gestao.Infrastructure.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>A composição com a API, sem o aparelho: dependência faltando só apareceria ao abrir o app.</summary>
public class ComposicaoDaApiTests
{
    [Fact]
    public void Todos_os_registros_e_telas_se_resolvem()
    {
        // Nada é chamado de verdade: o endereço não existe.
        var opcoes = new OpcoesDaApi(new Uri("https://api.invalid"), "AlicerceGestao/teste", false);
        using var provedor = new ServiceCollection()
            .AddAutenticacao()
            .AddMenu()
            .AddApresentacao()
            .AddApi(opcoes)
            .AddSingleton(new AvisoDeAmbiente(null))
            .AddSingleton<IArmazenamentoDeToken, ArmazenamentoEmMemoria>()
            .AddSingleton<IDialogos>(new DialogosFalsos())
            .AddSingleton<IConsultaNoSuite>(new SuiteFalso())
            .AddSingleton<INavegacao>(new NavegacaoFalsa())
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });

        var usuario = new Usuario(
            "Pessoa", "p@exemplo.com", "ADMIN", true, EtapaLogin.Ok, EscopoObras.Todas, new Dictionary<string, NivelAcesso>());
        var telas = provedor.GetServices<IModuloDeTela>().Select(m => m.Criar(usuario)).ToList();

        Assert.NotEmpty(telas);
        Assert.NotNull(provedor.GetRequiredService<CoordenadorDeRaiz>());
        Assert.NotNull(provedor.GetRequiredService<IAutenticacao>());
    }
}
