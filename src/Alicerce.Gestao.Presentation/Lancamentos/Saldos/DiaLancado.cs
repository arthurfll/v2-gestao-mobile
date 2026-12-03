using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public sealed record DiaLancado(string Rotulo, bool Selecionado, ICommand Abrir);
