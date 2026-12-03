using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Navegacao;
using Alicerce.Gestao.Infrastructure.Inicio;
using Alicerce.Gestao.Infrastructure.Simulacao;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Tests;

internal static class Telas
{
    public static PrincipalViewModel Principal(string email, bool semNumeros = false)
    {
        var armazenamento = new ArmazenamentoEmMemoria();
        var autenticacao = new AutenticacaoSimulada(armazenamento, TimeProvider.System);
        var sessao = new SessaoAtual(new CacheDeConsultas());
        sessao.Definir(ContasSimuladas.Todas.Single(c => c.Usuario.Email == email).Usuario);
        var montador = new ServiceCollection().AddMenu().BuildServiceProvider().GetRequiredService<MontadorDeMenu>();
        ILeitorDoPainelInicial painel = semNumeros
            ? new PainelInicialNaoIntegrado()
            : new PainelInicialSimulado(TimeProvider.System);
        return new PrincipalViewModel(
            sessao, montador, new Sair(autenticacao, armazenamento, sessao), painel, new AvisoDeAmbiente("teste"));
    }
}
