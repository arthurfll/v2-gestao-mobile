namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Último estoque lançado de cada obra dos contratos ativos e visíveis (<c>resumoEstoque</c>).</summary>
public sealed record ResumoDoEstoque(decimal Total, int Obras, int SemLancamento, IReadOnlyList<DateOnly> Competencias)
{
    public static ResumoDoEstoque De(IEnumerable<EstoqueNoResultado> estoque, Func<int, bool> considerar)
    {
        var itens = estoque.Where(e => considerar(e.Contrato)).ToList();
        return new(
            itens.Sum(i => i.Valor),
            itens.Count,
            itens.Count(i => i.Competencia is null),
            [.. itens.Select(i => i.Competencia).OfType<DateOnly>().Distinct().Order()]);
    }
}
