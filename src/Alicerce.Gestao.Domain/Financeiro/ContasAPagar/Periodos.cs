namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Períodos da Agenda.</summary>
public static class Periodos
{
    public const string Vencidos = "venc";
    public const string Hoje = "hoje";
    public const string Amanha = "amanha";
    public const string SeteDias = "7";
    public const string TrintaDias = "30";
    public const string Tudo = "tudo";
    public const string Livre = "livre";

    public static string Nome(string periodo) => periodo switch
    {
        Vencidos => "Vencidos sem baixa",
        Hoje => "Hoje",
        Amanha => "Amanhã",
        SeteDias => "Próximos 7 dias",
        TrintaDias => "Próximos 30 dias",
        Tudo => "Tudo em aberto",
        _ => "Período escolhido",
    };
}
