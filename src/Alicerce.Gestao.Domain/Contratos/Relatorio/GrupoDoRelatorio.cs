namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <param name="Nup">Só no reajuste com protocolo.</param>
/// <param name="SaldoDoNup">Todas as BMs do processo, mesmo as fora do recorte; nunca soma ao total.</param>
public sealed record GrupoDoRelatorio(
    string Chave,
    string Rotulo,
    string? Nup,
    decimal Subtotal,
    decimal? SaldoDoNup,
    IReadOnlyList<BmDoNup> BmsDoNup,
    IReadOnlyList<LinhaDoRelatorio> Linhas);
