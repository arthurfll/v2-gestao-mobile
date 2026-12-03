namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

public static class TiposDeEntrada
{
    public const string Obra = "obra";

    /// <summary>Captação de empréstimo ou financiamento: entra, mas não é receita (30/09/2026).</summary>
    public const string Emprestimo = "emprest";

    public const string Outra = "outra";
}
