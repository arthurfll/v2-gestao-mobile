using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Registros;

public static class RegistroDeTesouraria
{
    public static IServiceCollection AddTelasTesouraria(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "tesouraria", _ => new TesourariaViewModel(p.GetRequiredService<ILeitorDaTesouraria>())));
}
