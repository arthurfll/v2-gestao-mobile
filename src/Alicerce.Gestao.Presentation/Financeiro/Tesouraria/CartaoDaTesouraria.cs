using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Um dos cinco cartões do topo: rótulo, valor, contexto, barra e o que a web mostra ao passar o mouse.</summary>
public sealed partial class CartaoDaTesouraria : ObservableObject
{
    public required string Rotulo { get; init; }

    public required string Valor { get; init; }

    public required string Contexto { get; init; }

    /// <summary>Cartão principal: falta de caixa.</summary>
    public bool Falta { get; init; }

    /// <summary>Cartão principal: folga de caixa.</summary>
    public bool Folga { get; init; }

    public IReadOnlyList<Segmento> Barra { get; init; } = [];

    public IReadOnlyList<Legenda> Legendas { get; init; } = [];

    public IReadOnlyList<Detalhe> Detalhes { get; init; } = [];

    public string? RotuloDaAcao { get; init; }

    public IRelayCommand? Acao { get; init; }

    public bool TemBarra => Barra.Count > 0;

    public bool TemLegendas => Legendas.Count > 0;

    public bool TemAcao => Acao is not null;

    public string Descricao => $"{Rotulo}: {Valor}. {Contexto}";

    [ObservableProperty]
    public partial bool Aberto { get; set; }

    [RelayCommand]
    private void Alternar() => Aberto = !Aberto;
}
