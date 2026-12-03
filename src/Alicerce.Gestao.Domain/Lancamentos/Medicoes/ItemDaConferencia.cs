namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Diferença entre a lista do Power Apps e a relatorioobras encontrada na migração.</summary>
public sealed record ItemDaConferencia(
    int Id, DateOnly Competencia, TipoDeMedicao Tipo, decimal? ValorLista, decimal? ValorRelatorio,
    SituacaoDaConferencia Situacao, DecisaoDaConferencia Decisao, string Obra, string Contrato,
    string? DecididoPor = null, DateTimeOffset? DecididoEm = null);
