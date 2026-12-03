namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>Resposta de <c>GET /api/acompanhamento</c> (DadosAcomp, frontend/src/paginas/acompanhamento/desenho.ts).</summary>
/// <param name="RoboVistoEm">Última consulta do robô SOP, já no horário de Fortaleza.</param>
public sealed record DadosDoAcompanhamento(
    DateOnly Hoje,
    IReadOnlyList<MedicaoAReceber> Receber,
    IReadOnlyList<ContratoAReceber> Contratos,
    IReadOnlyList<MesAcompanhado> Mensal,
    IReadOnlyList<RecebimentoRecente> Recebimentos,
    DateTimeOffset? ErpLidoEm,
    IReadOnlyList<EventoDeMedicao> Eventos,
    DateTime? RoboVistoEm,
    int ReajustesPagos,
    IReadOnlyList<ReajustePago> ListaDePagos);
