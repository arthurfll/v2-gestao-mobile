namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Nota do Informakon que não se ligou a nenhuma medição (pedido de 29/09/2026).</summary>
public sealed record NotaSemMedicao(
    int SkCentro, string Numero, DateOnly Data, decimal Valor, decimal Liquido, decimal Aberto, decimal Retencao,
    string? Texto, int? ContratoId, string? Contrato, int? ObraId, string? Obra, int? Bm, DateOnly? Competencia,
    TipoDeMedicao Tipo, string? Empenho);
