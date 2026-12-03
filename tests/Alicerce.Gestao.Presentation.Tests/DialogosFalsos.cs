using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Tests;

internal sealed class DialogosFalsos : IDialogos
{
    public bool Resposta { get; set; } = true;

    public List<string> Perguntas { get; } = [];

    public Task<bool> ConfirmarAsync(string titulo, string mensagem, string confirmar, string cancelar)
    {
        Perguntas.Add(titulo);
        return Task.FromResult(Resposta);
    }
}
