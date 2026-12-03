using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Inicio;

/// <summary>Atalho de uma porta. Sem comando disponível, aparece como ainda não liberado (como na web).</summary>
public sealed record Atalho(string Titulo, ICommand? Abrir)
{
    public bool Disponivel => Abrir is not null;
}
