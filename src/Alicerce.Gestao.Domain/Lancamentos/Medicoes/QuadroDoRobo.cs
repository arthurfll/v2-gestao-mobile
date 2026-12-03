namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>O que o robô SOP cadastrou ou viu e precisa de alguém (08/10/2026).</summary>
public sealed record QuadroDoRobo(
    IReadOnlyList<ObraDoRobo> Obras, IReadOnlyList<ObraSemCadastro> SemCadastro, IReadOnlyList<ComposicaoPendente> Composicao)
{
    public int Total => Obras.Count + SemCadastro.Count + Composicao.Count;
}
