using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>Uma lista da ficha: notas, recebimentos ou os BMs do processo. Pode chegar depois da ficha.</summary>
public sealed partial class BlocoDaFicha(string titulo) : ObservableObject
{
    public string Titulo => titulo;

    public bool TemTitulo => titulo.Length > 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemTexto))]
    public partial string Texto { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Linhas { get; set; } = [];

    public bool TemTexto => Texto.Length > 0;
}
