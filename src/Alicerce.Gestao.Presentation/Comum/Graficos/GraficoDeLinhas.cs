namespace Alicerce.Gestao.Presentation.Comum.Graficos;

/// <summary>Linhas sobre um eixo comum, com o zero marcado. O App só desenha.</summary>
/// <param name="Rotulos">Um por posição do eixo; as séries podem ser mais curtas.</param>
public sealed record GraficoDeLinhas(
    IReadOnlyList<string> Rotulos, IReadOnlyList<SerieDeLinha> Series, string Descricao, bool SombrearNegativo = false,
    int Selecionada = -1)
{
    public static GraficoDeLinhas Vazio { get; } = new([], [], string.Empty);
}
