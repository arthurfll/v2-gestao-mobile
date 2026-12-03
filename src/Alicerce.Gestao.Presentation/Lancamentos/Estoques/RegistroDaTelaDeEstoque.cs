using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Lancamentos.Estoques;

public static class RegistroDaTelaDeEstoque
{
    public static IServiceCollection AddTelaDeEstoque(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela("estoque", _ => new EstoqueViewModel(
            p.GetRequiredService<ILeitorDeEstoque>(), p.GetRequiredService<IGravadorDeEstoque>(),
            p.GetRequiredService<IDialogos>(), p.GetRequiredService<TimeProvider>())));
}
