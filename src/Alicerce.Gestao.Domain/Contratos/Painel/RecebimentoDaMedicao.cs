namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <param name="Base"><c>BRUTO</c> quando o valor é o da nota.</param>
public sealed record RecebimentoDaMedicao(int Medicao, DateOnly Data, decimal Valor, string Fonte, string Base)
{
    public const string BaseBruta = "BRUTO";
}
