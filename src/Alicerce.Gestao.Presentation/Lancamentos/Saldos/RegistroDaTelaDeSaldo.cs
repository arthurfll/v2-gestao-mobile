using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public static class RegistroDaTelaDeSaldo
{
    public static IServiceCollection AddTelaDeSaldo(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela("saldo", usuario => new SaldoViewModel(
            p.GetRequiredService<ILeitorDeSaldo>(), p.GetRequiredService<IGravadorDeSaldo>(),
            p.GetRequiredService<ICadastroDeContasBancarias>(), p.GetRequiredService<IDialogos>(),
            p.GetRequiredService<TimeProvider>(), usuario)));
}
