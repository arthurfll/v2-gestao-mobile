using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Lancamentos.Cadastros;

/// <summary>Botão de uma barra de escolha (abas e filtros).</summary>
public sealed partial class EscolhaViewModel(string chave, ICommand escolher) : ObservableObject
{
    public string Chave => chave;

    public ICommand Escolher => escolher;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Descricao))]
    public partial string Rotulo { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Descricao))]
    public partial bool Marcada { get; set; }

    // A informação não fica só na cor.
    public string Descricao => Marcada ? $"{Rotulo}, selecionado" : Rotulo;
}
