using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;

public static class RegistroDaTelaDaFolha
{
    public static IServiceCollection AddTelaDaFolha(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela("folha", _ => new FolhaViewModel(p.GetRequiredService<ILeitorDaFolha>())));
}
