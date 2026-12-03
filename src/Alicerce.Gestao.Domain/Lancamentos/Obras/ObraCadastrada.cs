using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Domain.Lancamentos.Obras;

/// <summary>Obra como <c>GET /api/medicoes/apoio</c> a devolve.</summary>
/// <param name="Centros">Centros ativos da obra.</param>
/// <param name="ConferirRobo">Preenchido quando o robô criou a obra e alguém ainda precisa conferir.</param>
public sealed record ObraCadastrada(
    int Id, string Nome, string? Codigo, RegimeDeRetencao Regime, decimal? Pct, decimal AliqIss, decimal AliqInss,
    decimal AliqIr, OrgaoDaObra Orgao, bool Automacao, bool Ativa, int ContratoId, string Contrato,
    IReadOnlyList<CentroDeCusto> Centros, int? SkCentro = null, string? ConferirRobo = null)
{
    public const decimal IssPadrao = 5m;
    public const decimal InssPadrao = 11m;
    public const decimal IrPadrao = 1.2m;

    public bool AtivaSemCentro => Ativa && SkCentro is null;
}
