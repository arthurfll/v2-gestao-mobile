using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <param name="Acao">Abrir a medição ou ignorar a obra; nulo quando não há o que fazer.</param>
public sealed record ItemDoRobo(string Titulo, string Texto, ICommand? Acao = null, string? RotuloDaAcao = null)
{
    public bool TemAcao => Acao is not null;
}
