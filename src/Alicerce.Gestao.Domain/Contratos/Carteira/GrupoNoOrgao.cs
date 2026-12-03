using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <summary>Medições protocoladas ainda não pagas em uma mesma unidade do órgão.</summary>
public sealed record GrupoNoOrgao(string Unidade, IReadOnlyList<MedicaoAnalisada> Medicoes)
{
    public decimal Pendente => Medicoes.Sum(m => m.Pendente);

    public decimal DoNivel(int nivel) => Medicoes.Where(m => m.Nivel == nivel).Sum(m => m.Pendente);
}
