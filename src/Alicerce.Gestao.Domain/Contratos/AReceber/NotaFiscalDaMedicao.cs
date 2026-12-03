namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>Item de <c>GET /api/acompanhamento/notas/{id}</c>; o empenho é lido pelo servidor no texto da nota.</summary>
/// <param name="Regra">Como a nota foi ligada à medição: DIGITADA, TEXTO ou VALOR.</param>
public sealed record NotaFiscalDaMedicao(
    string Numero, string Regra, DateOnly Data, decimal Valor, decimal Liquido, decimal Aberto, string? Texto, string? Empenho);
