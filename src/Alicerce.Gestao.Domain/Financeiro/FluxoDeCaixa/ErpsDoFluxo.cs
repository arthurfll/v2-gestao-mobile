namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

public static class ErpsDoFluxo
{
    public const string G90 = "G";
    public const string Informakon = "I";

    public static string Nome(string erp) => erp == G90 ? "G90" : "Informakon";
}
