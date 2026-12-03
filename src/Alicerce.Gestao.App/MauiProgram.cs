using Alicerce.Gestao.App.Composicao;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Navegacao;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.Logging;

namespace Alicerce.Gestao.App;

/// <summary>Única raiz de composição do aplicativo.</summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services
            .AddAutenticacao()
            .AddMenu()
            .AddApresentacao()
            .AddAparelho()
            .AddFonteDeDados();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
