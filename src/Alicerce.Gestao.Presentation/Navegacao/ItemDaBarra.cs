using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>Um lugar da barra inferior. Fica invisível, sem mover os demais, quando o perfil não tem a área.</summary>
public sealed partial class ItemDaBarra(string titulo, string chave, bool visivel, ICommand abrir) : ObservableObject
{
    public string Titulo => titulo;

    public bool Visivel => visivel;

    public ICommand Abrir => abrir;

    public string Icone => Selecionado ? $"aba_{chave}_ativa.png" : $"aba_{chave}.png";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Icone))]
    public partial bool Selecionado { get; set; }
}
