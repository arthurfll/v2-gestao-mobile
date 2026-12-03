using System.Windows.Input;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Um credor no mapa de vencidos: quanto há em cada tempo de atraso.</summary>
public sealed record LinhaDeCalor(
    string Nome, string Total, CelulaDeCalor Ate7, CelulaDeCalor Ate30, CelulaDeCalor Ate90, CelulaDeCalor Mais90,
    Detalhe Detalhe)
{
    public bool Selecionada { get; init; }

    public ICommand? Abrir { get; init; }

    public string Descricao => $"{Nome}: total {Total}; até 7 dias {Ouzero(Ate7)}; 8 a 30 {Ouzero(Ate30)}; "
        + $"31 a 90 {Ouzero(Ate90)}; mais de 90 {Ouzero(Mais90)}";

    private static string Ouzero(CelulaDeCalor celula) => celula.Texto.Length == 0 ? "nada" : celula.Texto;
}
