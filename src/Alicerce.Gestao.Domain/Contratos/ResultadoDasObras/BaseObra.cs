namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>
/// Base percentual aprovada (18/10/2026): receita e base separadas. A Econômica mantém medido + reajustes na receita e
/// usa só as medições na base; a Financeira mantém o caixa na receita e retira da base só o líquido dos reajustes
/// recebidos. Bloqueio ("a conferir") preserva os números em dinheiro.
/// </summary>
public sealed record BaseObra(decimal Receita, decimal ReajusteRecebido, decimal BaseDoPercentual, IReadOnlyList<string> Motivos)
{
    public bool Bloqueada => Motivos.Count > 0;

    /// <summary>Margem sobre a base; nula quando bloqueada ou com base zero — nunca divide pela receita total.</summary>
    public decimal? Margem(decimal resultado) => Bloqueada || BaseDoPercentual <= 0 ? null : resultado / BaseDoPercentual;
}
