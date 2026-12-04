using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <summary>
/// Um BM a receber. Etapa, idade e saldo vêm classificados pelo servidor (backend/app/relatorio_medicoes.py);
/// o app não os recalcula. Retenção nula é "não informada", diferente de zero.
/// </summary>
public sealed record LinhaDoRelatorio(
    int Id,
    string Contrato,
    string Obra,
    int? Bm,
    TipoDeMedicao Tipo,
    DateOnly? Competencia,
    decimal Bruto,
    decimal? Retencao,
    decimal Recebido,
    decimal Saldo,
    string? Status,
    string? Processo,
    string? Protocolo,
    string? Unidade,
    string? Situacao,
    EtapaDoRelatorio? Etapa,
    bool Parado,
    bool Alerta,
    string? Idade,
    IReadOnlyList<NotaDoRelatorio> Notas);
