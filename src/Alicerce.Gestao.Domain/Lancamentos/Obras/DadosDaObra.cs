namespace Alicerce.Gestao.Domain.Lancamentos.Obras;

/// <summary>Corpo de <c>POST</c>/<c>PUT /api/medicoes/obras</c>.</summary>
public sealed record DadosDaObra(
    int ContratoId, string Nome, string? Codigo, OrgaoDaObra Orgao, bool Automacao, RegimeDeRetencao Regime, decimal? Pct,
    decimal AliqIss, decimal AliqInss, decimal AliqIr, bool Ativa, IReadOnlyList<int> Centros);
