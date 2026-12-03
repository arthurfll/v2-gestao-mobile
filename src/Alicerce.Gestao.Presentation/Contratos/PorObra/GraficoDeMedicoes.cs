namespace Alicerce.Gestao.Presentation.Contratos.PorObra;

public sealed record GraficoDeMedicoes(IReadOnlyList<ColunaNoGrafico> Colunas, string Descricao, int Selecionada = -1)
{
    public static GraficoDeMedicoes Vazio { get; } = new([], string.Empty);
}
