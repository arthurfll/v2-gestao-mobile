using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Navegacao;

public sealed record ItemDeMenu(string Titulo, ICommand Abrir);
