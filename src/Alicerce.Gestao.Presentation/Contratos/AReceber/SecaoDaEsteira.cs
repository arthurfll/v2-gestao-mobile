using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>
/// Uma lista dentro de um quadro da esteira. A web mostra o que cabe e resume o resto em "+N"; aqui são os
/// primeiros cartões e um botão que abre os demais.
/// </summary>
public sealed partial class SecaoDaEsteira : ObservableObject
{
    public const int CartoesNaTela = 3;

    private readonly IReadOnlyList<ItemDeContratos> _todos;

    public SecaoDaEsteira(string chave, string? nome, string resumo, IReadOnlyList<ItemDeContratos> cartoes, string rotuloDoResto)
    {
        Chave = chave;
        Nome = nome ?? string.Empty;
        Resumo = resumo;
        _todos = cartoes;
        RotuloDoResto = rotuloDoResto;
        Cartoes = [.. cartoes.Take(CartoesNaTela)];
    }

    public string Chave { get; }

    public string Nome { get; }

    public string Resumo { get; }

    public bool TemNome => Nome.Length > 0;

    public bool Vazia => _todos.Count == 0;

    public bool HaMais => _todos.Count > CartoesNaTela;

    /// <summary>"+ 4 (R$ 1,2 mi)", o resto como a web resume.</summary>
    public string RotuloDoResto { get; }

    public string RotuloDoBotao => Aberta ? "Mostrar menos" : RotuloDoResto;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Cartoes { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RotuloDoBotao))]
    public partial bool Aberta { get; set; }

    partial void OnAbertaChanged(bool value) => Cartoes = [.. value ? _todos : _todos.Take(CartoesNaTela)];

    [RelayCommand]
    private void Alternar() => Aberta = !Aberta;
}
