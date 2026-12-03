using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.PorObra;

public sealed record EtapaDoAReceber(string Etapa, string Nome, IReadOnlyList<MedicaoAnalisada> Medicoes)
{
    public decimal Valor => Medicoes.Sum(m => m.Pendente);

    /// <summary>A pendência mais parada da etapa.</summary>
    public int Nivel => Medicoes.Select(m => m.Nivel).Append(0).Max();
}
