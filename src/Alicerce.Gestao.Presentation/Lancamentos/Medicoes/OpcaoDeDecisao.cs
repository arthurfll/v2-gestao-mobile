using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <param name="Liberada">Falso quando a decisão é só do Super Admin e quem vê não é.</param>
public sealed record OpcaoDeDecisao(string Rotulo, bool Liberada, ICommand Escolher);
