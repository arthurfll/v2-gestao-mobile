namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Entradas e saídas por semana e as duas linhas de saldo, prontas para desenhar.</summary>
public sealed record GraficoDaProjecao(
    IReadOnlyList<SemanaNoGrafico> Semanas, decimal LimiteLivre, int SemanaDoMenor, string TextoDoMenor,
    string FimNoErp, string FimNoCenario, string Descricao, int Selecionada = -1)
{
    public static GraficoDaProjecao Vazio { get; } = new([], 0, -1, string.Empty, string.Empty, string.Empty, string.Empty);

    public int Realizadas => Semanas.Count(s => s.Realizada);
}
