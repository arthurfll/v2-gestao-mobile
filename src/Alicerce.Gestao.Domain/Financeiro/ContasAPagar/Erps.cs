namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

public static class Erps
{
    public const string G90 = "G90";
    public const string Informakon = "IK";

    public static string Nome(string erp) => erp == Informakon ? "Informakon" : G90;
}
