namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <param name="SobreMedido">Nulo quando a obra não tem medido no período.</param>
/// <param name="Pesada">Mais de 1,5× a mediana das obras.</param>
public sealed record ObraNaFolha(
    string Nome, decimal MediaMensal, decimal Total, decimal Medido, decimal? SobreMedido, bool Pesada, int Rescisoes)
{
    public bool Escritorio => Nome == Categorias.GrupoEscritorio;
}
