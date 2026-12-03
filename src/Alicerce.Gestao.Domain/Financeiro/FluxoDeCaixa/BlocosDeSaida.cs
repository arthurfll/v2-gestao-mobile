namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

public static class BlocosDeSaida
{
    private static readonly string[] Investimentos = ["Imobilizado", "Investimento em Imóveis"];

    public static IReadOnlyList<BlocoDeSaida> Todos { get; } =
        [BlocoDeSaida.Operacional, BlocoDeSaida.Investimento, BlocoDeSaida.Divida, BlocoDeSaida.Socios];

    public static string Nome(BlocoDeSaida bloco) => bloco switch
    {
        BlocoDeSaida.Operacional => "SAÍDAS OPERACIONAIS",
        BlocoDeSaida.Investimento => "INVESTIMENTOS",
        BlocoDeSaida.Divida => "DÍVIDA",
        _ => "RETIRADA DE SÓCIOS",
    };

    public static BlocoDeSaida De(Saida saida) =>
        saida.Tipo == TiposDeDespesa.Banco ? BlocoDeSaida.Divida
        : saida.Tipo == TiposDeDespesa.Socios ? BlocoDeSaida.Socios
        : Investimentos.Contains(saida.Grupo) ? BlocoDeSaida.Investimento
        : BlocoDeSaida.Operacional;
}
