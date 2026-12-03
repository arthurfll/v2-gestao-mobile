namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <param name="RecebidoErp">Recebido líquido que o ERP mostra para a medição.</param>
/// <param name="Pendente">Líquido ainda a receber, calculado pelo servidor.</param>
public sealed record MedicaoLancada(
    int Id,
    int Obra,
    TipoDeMedicao Tipo,
    int? Bm,
    DateOnly Competencia,
    decimal Bruto,
    decimal Retencao,
    string Status,
    bool Protocolada,
    string? Processo,
    string? Protocolo,
    string? Unidade,
    string? Situacao,
    DateOnly? Tramitou,
    DateOnly? Entrega,
    bool Paga,
    decimal? RecebidoErp,
    decimal? Pendente);
