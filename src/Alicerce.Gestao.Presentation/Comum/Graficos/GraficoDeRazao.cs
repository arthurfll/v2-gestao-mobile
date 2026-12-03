namespace Alicerce.Gestao.Presentation.Comum.Graficos;

/// <summary>Faixa estreita de percentuais sob um gráfico de colunas (sem segundo eixo).</summary>
public sealed record GraficoDeRazao(IReadOnlyList<Linha> Linhas, string Rotulo, Faixa? Faixa = null)
{
    public static GraficoDeRazao Vazio { get; } = new([], string.Empty);
}
