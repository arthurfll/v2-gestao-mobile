namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="Mes">Competência (primeiro dia do mês).</param>
/// <param name="Valor">Valor bruto, parte da Alicerce.</param>
/// <param name="Retido">Retido na nota; nulo quando não há valor informado nem regra na obra.</param>
/// <param name="RetidoPelaRegra">A retenção ainda não foi informada na medição.</param>
/// <param name="Pendente">A receber calculado pelo servidor.</param>
public sealed record MedicaoNoResultado(
    int Contrato,
    int Id,
    int? Bm,
    bool Reajuste,
    DateOnly Mes,
    decimal Valor,
    string Status,
    decimal RecebidoLiquido,
    DateOnly? UltimoRecebimento,
    decimal Liquido,
    decimal? Retido,
    bool RetidoPelaRegra,
    decimal? Pendente)
{
    /// <summary>O mesmo pendente da Tesouraria, da Carteira e de Medições a receber.</summary>
    public decimal AReceber => Pendente ?? Math.Max(0, Liquido - RecebidoLiquido);
}
