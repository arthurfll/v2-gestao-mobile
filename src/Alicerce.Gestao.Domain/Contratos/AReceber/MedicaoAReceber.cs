using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <param name="AReceber">Líquido de retenção, já descontado o recebido no ERP.</param>
public sealed record MedicaoAReceber(
    int Id,
    string Contrato,
    string Obra,
    int? Bm,
    TipoDeMedicao Tipo,
    DateOnly Competencia,
    decimal Bruto,
    decimal AReceber,
    decimal Recebido,
    DateOnly? UltimoRecebimento,
    int IdStatus,
    string Status,
    bool Protocolada,
    string? Processo,
    string? Protocolo,
    string? Unidade,
    string? Situacao,
    DateOnly? Tramitou,
    DateOnly? Entrega,
    string Orgao,
    UltimaMudanca? Mudou);
