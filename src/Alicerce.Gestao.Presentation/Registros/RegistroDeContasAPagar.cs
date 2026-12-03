using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Registros;

public static class RegistroDeContasAPagar
{
    public static IServiceCollection AddTelasContasAPagar(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "contaspagar", _ => new ContasAPagarViewModel(p.GetRequiredService<ILeitorDasContasAPagar>())));
}
