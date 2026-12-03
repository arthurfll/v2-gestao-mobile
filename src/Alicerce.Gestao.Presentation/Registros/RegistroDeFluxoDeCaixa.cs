using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Registros;

public static class RegistroDeFluxoDeCaixa
{
    public static IServiceCollection AddTelasFluxoDeCaixa(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "fluxo", _ => new FluxoDeCaixaViewModel(p.GetRequiredService<ILeitorDoFluxoDeCaixa>())));
}
