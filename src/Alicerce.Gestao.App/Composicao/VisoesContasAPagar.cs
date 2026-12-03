using Alicerce.Gestao.App.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

namespace Alicerce.Gestao.App.Composicao;

internal static class VisoesContasAPagar
{
    public static IServiceCollection AddVisoesContasAPagar(this IServiceCollection servicos) =>
        servicos.AddVisao<ContasAPagarViewModel, ContasAPagarView>();
}
