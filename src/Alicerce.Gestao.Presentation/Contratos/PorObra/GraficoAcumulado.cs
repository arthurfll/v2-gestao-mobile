namespace Alicerce.Gestao.Presentation.Contratos.PorObra;

/// <param name="Contrato">Linha tracejada do valor do contrato; zero quando não há.</param>
public sealed record GraficoAcumulado(IReadOnlyList<PontoAcumulado> Pontos, decimal Contrato, string Descricao, int Selecionado = -1)
{
    public static GraficoAcumulado Vazio { get; } = new([], 0, string.Empty);
}
