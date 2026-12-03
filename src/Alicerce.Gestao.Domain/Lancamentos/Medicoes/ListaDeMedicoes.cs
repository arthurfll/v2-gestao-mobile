namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Resposta de <c>GET /api/medicoes</c>.</summary>
public sealed record ListaDeMedicoes(
    IReadOnlyList<MedicaoDaLista> Medicoes, int ConferenciaPendente, IReadOnlyList<NotaSemMedicao> NotasSemMedicao,
    QuadroDoRobo Robo);
