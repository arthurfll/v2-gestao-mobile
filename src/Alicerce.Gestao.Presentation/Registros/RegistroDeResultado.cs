using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Registros;

public static class RegistroDeResultado
{
    public static IServiceCollection AddTelasResultado(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "resultado", _ => new ResultadoViewModel(p.GetRequiredService<ILeitorDoResultado>())));
}
