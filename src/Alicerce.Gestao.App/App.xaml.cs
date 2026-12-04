using Alicerce.Gestao.App.Autenticacao;
using Alicerce.Gestao.App.Navegacao;

namespace Alicerce.Gestao.App;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly Func<InicializacaoPage> _inicializacao;

    public App(Func<InicializacaoPage> inicializacao)
    {
        InitializeComponent();
        _inicializacao = inicializacao;

        // Somente tema claro (decisão da empresa, 23/09/2026 — frontend/src/estilo.css).
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var janela = new Window(_inicializacao()) { Title = "Alicerce Gestão" };
        janela.Resumed += (_, _) => (janela.Page as PrincipalPage)?.Retomar();

#if DEBUG && WINDOWS
        // No Windows o app é testado com o tamanho de um telefone.
        janela.Width = 390;
        janela.Height = 844;
#endif

        return janela;
    }
}
