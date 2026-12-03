using System.Windows.Input;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.Painel;

/// <summary>
/// Uma linha das listas de contratos: o que na web é a linha de uma tabela. Tocar abre o detalhe (a dica da web);
/// sem detalhe, tocar faz a ação.
/// </summary>
public sealed partial class ItemDeContratos : ObservableObject
{
    public required string Chave { get; init; }

    public required string Titulo { get; init; }

    public string Subtitulo { get; init; } = string.Empty;

    public string Complemento { get; init; } = string.Empty;

    public string Valor { get; init; } = string.Empty;

    public string NotaDoValor { get; init; } = string.Empty;

    /// <summary>Token da cor da borda esquerda; vazio quando não há.</summary>
    public string Cor { get; init; } = string.Empty;

    public bool Alerta { get; init; }

    public IReadOnlyList<Segmento> Barra { get; init; } = [];

    public IReadOnlyList<Etiqueta> Etiquetas { get; init; } = [];

    public Detalhe? Detalhe { get; init; }

    public string RotuloDaAcao { get; init; } = string.Empty;

    public ICommand? Acao { get; init; }

    public bool TemSubtitulo => Subtitulo.Length > 0;

    public bool TemComplemento => Complemento.Length > 0;

    public bool TemValor => Valor.Length > 0;

    public bool TemNotaDoValor => NotaDoValor.Length > 0;

    public bool TemCor => Cor.Length > 0;

    public bool TemBarra => Barra.Count > 0;

    public bool TemEtiquetas => Etiquetas.Count > 0;

    public bool TemAcaoNoDetalhe => Detalhe is not null && Acao is not null;

    // A informação não fica só na cor nem na barra.
    public string Descricao => string.Join(
        ". ",
        new[] { Titulo, Subtitulo, Complemento, Valor, NotaDoValor }.Where(t => t.Length > 0)
            .Concat(Etiquetas.Select(e => e.Texto)));

    [ObservableProperty]
    public partial bool Aberto { get; set; }

    [RelayCommand]
    private void Tocar()
    {
        if (Detalhe is null)
        {
            Acao?.Execute(null);
        }
        else
        {
            Aberto = !Aberto;
        }
    }
}
