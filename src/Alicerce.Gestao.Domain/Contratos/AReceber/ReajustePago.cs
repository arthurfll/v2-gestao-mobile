namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <param name="PagoEm">Nulo quando foi pago antes da migração.</param>
public sealed record ReajustePago(
    int Id, string Contrato, string Obra, int? Bm, DateOnly Competencia, decimal Liquido, string? Protocolo, DateOnly? PagoEm);
