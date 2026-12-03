namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>
/// Filtros (v3, 08/10/2026, revisão do especialista em folha): Período, Tipo, Local e Obra valem para cartões,
/// manchete, gráfico principal, "onde está a folha" e lançamentos; estrutura e "de cada R$ 100" seguem só o período.
/// </summary>
/// <param name="Ano">Nulo significa os últimos 12 meses fechados.</param>
public sealed record FiltroDaFolha(int? Ano = null, string? Tipo = null, string? Local = null, string? Obra = null);
