using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Um botão de um grupo em que só um fica marcado.</summary>
public sealed record Escolha(string Rotulo, bool Marcada, ICommand Escolher)
{
    // A marcação não fica só na cor.
    public string Descricao => Marcada ? $"{Rotulo}, selecionado" : Rotulo;
}
