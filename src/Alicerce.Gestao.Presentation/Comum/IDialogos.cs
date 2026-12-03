namespace Alicerce.Gestao.Presentation.Comum;

/// <summary>Perguntas ao usuário; a implementação é do aparelho.</summary>
public interface IDialogos
{
    Task<bool> ConfirmarAsync(string titulo, string mensagem, string confirmar, string cancelar);
}
