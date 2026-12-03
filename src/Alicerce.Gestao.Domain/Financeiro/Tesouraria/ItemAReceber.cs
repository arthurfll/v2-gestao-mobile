namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Medição ou reajuste com valor pendente, na parte da Alicerce.</summary>
/// <param name="Bruto">Valor da medição.</param>
/// <param name="Valor">O que ainda falta receber, já sem a retenção.</param>
public sealed record ItemAReceber(
    string Contrato, string? Numero, string Obra, int? Bm, string Tipo, bool Protocolada,
    DateOnly Competencia, decimal Bruto, decimal Valor)
{
    public const string Medicao = "MEDICAO";

    public const string Reajuste = "REAJUSTE";
}
