using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>No detalhe de uma linha: o valor em uma coluna; tocar abre os lançamentos.</summary>
public sealed record ValorDaColuna(string Coluna, string Valor, string AnoAnterior, ICommand? Abrir)
{
    public bool TemLancamentos => Abrir is not null;

    public bool TemAnoAnterior => AnoAnterior.Length > 0;

    public string Descricao => $"{Coluna}: {Valor}. {AnoAnterior}";
}
