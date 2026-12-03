using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Linha com nome, valor e barra; tocar abre o detalhe ou a conta.</summary>
public sealed partial class LinhaComBarra : ObservableObject
{
    public LinhaComBarra(
        string nome, string apoio, string valor, IntervaloDeBarra barra, bool alerta = false,
        Detalhe? detalhe = null, IRelayCommand? abrir = null)
    {
        (Nome, Apoio, Valor, Barra, Alerta, Detalhe) = (nome, apoio, valor, barra, alerta, detalhe);
        Abrir = abrir ?? new RelayCommand(() => Aberta = !Aberta);
    }

    public string Nome { get; }

    public string Apoio { get; }

    public bool TemApoio => Apoio.Length > 0;

    public string Valor { get; }

    public IntervaloDeBarra Barra { get; }

    public bool Alerta { get; }

    public Detalhe? Detalhe { get; }

    public IRelayCommand Abrir { get; }

    public string Descricao => (Alerta ? "Alerta. " : string.Empty) + $"{Nome} {Apoio}: {Valor}";

    [ObservableProperty]
    public partial bool Aberta { get; set; }
}
