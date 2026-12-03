using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.PorObra;

/// <summary>Uma coluna do gráfico de medições: uma medição ou, com várias obras, um mês inteiro.</summary>
public sealed record ColunaDeMedicoes(DateOnly Competencia, IReadOnlyList<MedicaoAnalisada> Itens)
{
    public decimal Liquido => Itens.Sum(m => m.Liquido);

    public decimal Recebido => Itens.Sum(m => m.Recebido);

    public decimal Pendente => Itens.Sum(m => m.Pendente);

    public bool SoReajuste => Itens.All(m => m.Reajuste);

    public decimal PendenteDoNivel(int nivel) => Itens.Where(m => m.Nivel == nivel).Sum(m => m.Pendente);
}
