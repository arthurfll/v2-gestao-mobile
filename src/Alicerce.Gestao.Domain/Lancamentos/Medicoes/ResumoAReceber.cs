namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Os quatro indicadores do topo: sempre sobre todas as medições, não sobre o filtro.</summary>
public sealed record ResumoAReceber(
    decimal SemReajustes, int QuantidadeSemReajustes, decimal Ate30, decimal Ate60, decimal Reajustes)
{
    public static ResumoAReceber De(IEnumerable<MedicaoDaLista> medicoes)
    {
        var pendentes = medicoes.Where(m => m.Pendente > 0).ToList();
        decimal Soma(Func<MedicaoDaLista, bool> quais) => pendentes.Where(quais).Sum(m => m.Pendente);
        return new(
            Soma(m => m.Faixa != FaixaAReceber.Reajuste),
            pendentes.Count(m => m.Faixa != FaixaAReceber.Reajuste),
            Soma(m => m.Faixa == FaixaAReceber.Ate30),
            Soma(m => m.Faixa == FaixaAReceber.Ate60),
            Soma(m => m.Faixa == FaixaAReceber.Reajuste));
    }
}
