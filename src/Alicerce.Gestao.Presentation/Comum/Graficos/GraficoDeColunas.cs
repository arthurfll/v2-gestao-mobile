namespace Alicerce.Gestao.Presentation.Comum.Graficos;

/// <summary>Colunas empilhadas, prontas para desenhar. O App só desenha.</summary>
public sealed record GraficoDeColunas(IReadOnlyList<Coluna> Colunas, string Descricao, int Selecionada = -1)
{
    public static GraficoDeColunas Vazio { get; } = new([], string.Empty);
}
