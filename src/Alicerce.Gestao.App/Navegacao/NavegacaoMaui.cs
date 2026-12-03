using Alicerce.Gestao.App.Autenticacao;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.App.Navegacao;

public sealed class NavegacaoMaui(
    Func<EntradaPage> entrada, Func<TrocaDeSenhaPage> trocaDeSenha, Func<PrincipalPage> principal) : INavegacao
{
    public void IrPara(Raiz raiz)
    {
        if (MainThread.IsMainThread)
        {
            Trocar(raiz);
        }
        else
        {
            MainThread.BeginInvokeOnMainThread(() => Trocar(raiz));
        }
    }

    private void Trocar(Raiz raiz)
    {
        var janela = Microsoft.Maui.Controls.Application.Current!.Windows[0];
        switch (raiz)
        {
            // A tela que já está aberta não é recriada: o que foi digitado continua nela.
            case Raiz.Entrada when janela.Page is not EntradaPage:
                janela.Page = entrada();
                break;
            case Raiz.TrocaDeSenha when janela.Page is not TrocaDeSenhaPage:
                janela.Page = trocaDeSenha();
                break;
            // O menu depende das permissões: é sempre montado de novo.
            case Raiz.Principal:
                janela.Page = principal();
                break;
        }
    }
}
