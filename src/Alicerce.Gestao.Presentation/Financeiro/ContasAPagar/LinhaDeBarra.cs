using System.Windows.Input;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Uma linha com nome, barra e valor; tocar filtra e mostra o detalhe.</summary>
public sealed record LinhaDeBarra(string Nome, string Valor, string Complemento, IReadOnlyList<Segmento> Barra, Detalhe Detalhe)
{
    /// <summary>Segunda barra (o "a receber" da obra).</summary>
    public IReadOnlyList<Segmento> Comparacao { get; init; } = [];

    public bool TemComparacao => Comparacao.Count > 0;

    public bool Alerta { get; init; }

    public bool Selecionada { get; init; }

    public ICommand? Abrir { get; init; }

    public string Descricao => $"{Nome}: {Valor} {Complemento}".TrimEnd() + (Selecionada ? ", selecionado" : string.Empty);
}
