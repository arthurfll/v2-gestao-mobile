using System.Windows.Input;
using Alicerce.Gestao.Domain.Navegacao;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>Uma página da área aberta, na barra de cima: ícone com o nome embaixo.</summary>
public sealed partial class SubAba(Pagina pagina, TipoDeArea tipo, ICommand abrir) : ObservableObject
{
    public Pagina Pagina => pagina;

    public string Titulo => pagina.Titulo;

    public bool Lancamento => tipo == TipoDeArea.Lancamento;

    public bool Administracao => tipo == TipoDeArea.Administracao;

    public ICommand Abrir => abrir;

    public string Icone => $"sub_{pagina.Rota.Replace('/', '_')}{(Selecionada ? "_ativa" : string.Empty)}.png";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Icone))]
    public partial bool Selecionada { get; set; }
}
