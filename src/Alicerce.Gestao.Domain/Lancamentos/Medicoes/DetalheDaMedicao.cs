using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Resposta de <c>GET /api/medicoes/{id}</c>; o regime é o da medição ou, sem ele, o da obra.</summary>
public sealed record DetalheDaMedicao(
    int Id, DadosDaMedicao Dados, IReadOnlyList<EventoDoHistorico> Historico, IReadOnlyList<NotaLigada> Notas);
