using Alicerce.Gestao.App.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.App.Composicao;

internal static class VisoesFluxoDeCaixa
{
    public static IServiceCollection AddVisoesFluxoDeCaixa(this IServiceCollection servicos) =>
        servicos.AddVisao<FluxoDeCaixaViewModel, FluxoDeCaixaView>();
}
