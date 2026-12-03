namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <summary>Resposta de <c>GET /api/painel/contratos</c> (DadosContratos, frontend/src/paginas/contratos/modelo.ts).</summary>
public sealed record DadosDeContratos(
    DateOnly Hoje,
    IReadOnlyList<ContratoCadastrado> Contratos,
    IReadOnlyList<CidadeDoContrato> Cidades,
    IReadOnlyList<ObraDoContrato> Obras,
    IReadOnlyList<MedicaoLancada> Medicoes,
    IReadOnlyList<RecebimentoDaMedicao> Recebimentos,
    IReadOnlyList<CentroLigado> CentrosDosContratos,
    IReadOnlyList<CentroLigado> CentrosDasObras);
