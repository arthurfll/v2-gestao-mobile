using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Corpo de <c>POST /api/medicoes/calcular</c>, <c>POST</c> e <c>PUT /api/medicoes</c>.</summary>
public sealed record DadosDaMedicao(
    int ObraId, int? Bm, TipoDeMedicao Tipo, DateOnly? Competencia, decimal Valor, int IdStatus, string? StatusProcesso,
    string? Protocolo, string? SituacaoProtocolo, decimal? EmpenhoPago, decimal? EmpenhoPendente, string? Nf,
    string? Observacao, bool NotaPaga, bool Terceirizado, bool EmpenhadoPendente, RegimeDeRetencao? Regime, decimal? Pct,
    IReadOnlyList<ParcelaDeServico>? Composicao, decimal? RetencaoInformada, DateOnly? EntregaPrefeitura);
