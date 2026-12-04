using Alicerce.Gestao.App.Contratos;
using Alicerce.Gestao.Presentation.Contratos.AReceber;
using Alicerce.Gestao.Presentation.Contratos.Carteira;
using Alicerce.Gestao.Presentation.Contratos.PorObra;

namespace Alicerce.Gestao.App.Composicao;

internal static class VisoesCarteira
{
    public static IServiceCollection AddVisoesCarteira(this IServiceCollection servicos) => servicos
        .AddVisao<CarteiraViewModel, CarteiraView>()
        .AddVisao<PorObraViewModel, PorObraView>()
        .AddVisao<AcompanhamentoViewModel, AcompanhamentoView>();
}
