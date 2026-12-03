using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

public sealed record DetalheDaLinha(string Titulo, string Resumo, IReadOnlyList<ValorDaColuna> Colunas, ICommand? AbrirFicha)
{
    public bool TemFicha => AbrirFicha is not null;
}
