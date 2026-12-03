using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Cartão da Agenda: tocar escolhe o período; o do caixa abre a explicação.</summary>
/// <param name="Periodo">Período que o cartão escolhe; nulo no do caixa.</param>
public sealed record CartaoDaAgenda(
    string? Periodo, string Rotulo, string Valor, string Contexto, bool EmAviso, bool Marcado, string? Nota = null,
    ICommand? Tocar = null)
{
    public bool TemNota => Nota is not null;

    public string Descricao => (EmAviso ? "Atenção. " : string.Empty) + $"{Rotulo}: {Valor}" + (Marcado ? ", selecionado" : string.Empty);
}
