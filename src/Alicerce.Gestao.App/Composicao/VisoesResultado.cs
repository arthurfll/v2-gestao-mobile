using Alicerce.Gestao.App.Contratos;
using Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.App.Composicao;

internal static class VisoesResultado
{
    public static IServiceCollection AddVisoesResultado(this IServiceCollection servicos) =>
        servicos.AddVisao<ResultadoViewModel, ResultadoView>();
}
