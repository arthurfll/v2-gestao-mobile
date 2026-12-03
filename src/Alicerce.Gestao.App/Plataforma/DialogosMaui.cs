using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.App.Plataforma;

public sealed class DialogosMaui : IDialogos
{
    public Task<bool> ConfirmarAsync(string titulo, string mensagem, string confirmar, string cancelar) =>
        Microsoft.Maui.Controls.Application.Current!.Windows[0].Page!.DisplayAlertAsync(titulo, mensagem, confirmar, cancelar);
}
