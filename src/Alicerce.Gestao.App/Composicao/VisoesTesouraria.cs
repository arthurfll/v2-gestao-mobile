using Alicerce.Gestao.App.Financeiro.Tesouraria;
using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

namespace Alicerce.Gestao.App.Composicao;

internal static class VisoesTesouraria
{
    public static IServiceCollection AddVisoesTesouraria(this IServiceCollection servicos) =>
        servicos.AddVisao<TesourariaViewModel, TesourariaView>();
}
