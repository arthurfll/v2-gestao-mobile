using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Comum;

/// <summary>Cartão de indicador: rótulo, valor e contexto; tocar abre a explicação.</summary>
public sealed partial class IndicadorViewModel(string rotulo, string valor, string contexto, Tom tom, Detalhe? detalhe)
    : ObservableObject
{
    public string Rotulo => rotulo;

    public string Valor => valor;

    public string Contexto => contexto;

    public bool TemContexto => contexto.Length > 0;

    public Tom Tom => tom;

    public bool EmAviso => tom == Tom.Aviso;

    public bool EmAlerta => tom == Tom.Alerta;

    // A informação não fica só na cor.
    public string Descricao => tom switch
    {
        Tom.Alerta => $"Alerta. {rotulo}: {valor}",
        Tom.Aviso => $"Atenção. {rotulo}: {valor}",
        _ => $"{rotulo}: {valor}",
    };

    public Detalhe? Detalhe => detalhe;

    public bool TemDetalhe => detalhe is not null;

    [ObservableProperty]
    public partial bool Aberto { get; set; }

    [RelayCommand]
    private void Alternar() => Aberto = TemDetalhe && !Aberto;
}
