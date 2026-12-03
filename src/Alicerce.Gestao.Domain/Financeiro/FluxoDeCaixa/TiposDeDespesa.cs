namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

public static class TiposDeDespesa
{
    public const string Banco = "banco";
    public const string Socios = "socios";

    public static IReadOnlyList<(string Chave, string Nome)> Todos { get; } =
    [
        ("pj", "Fornecedor PJ"), ("pf", "Pessoa física"), ("folha", "Folha e encargos"), ("imposto", "Impostos"),
        (Banco, "Banco / dívida"), ("adiant", "Adiantamento"), ("cupom", "Cartão / cupons"), (Socios, "Retirada de sócios"),
    ];

    public static string Nome(string chave) => Todos.FirstOrDefault(t => t.Chave == chave).Nome ?? chave;
}
