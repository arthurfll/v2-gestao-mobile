using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Lancamentos.Cadastros;

internal static class Perguntas
{
    public static Task<bool> FecharSemSalvarAsync(this IDialogos dialogos) => dialogos.ConfirmarAsync(
        "Alterações não salvas", "Há alterações não salvas. Fechar mesmo assim?", "Fechar", "Continuar editando");
}
