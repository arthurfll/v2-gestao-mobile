using Alicerce.Gestao.App.Navegacao;

namespace Alicerce.Gestao.App.Composicao;

internal static class RegistroDeVisoes
{
    public static IServiceCollection AddVisao<TViewModel, TVisao>(this IServiceCollection servicos)
        where TVisao : View, new() => servicos
        .AddSingleton(new VisaoDeTela(typeof(TViewModel), () => new TVisao()));
}
