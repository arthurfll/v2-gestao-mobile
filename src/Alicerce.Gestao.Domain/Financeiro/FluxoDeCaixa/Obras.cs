namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Filtro de obra: um nome ou um dos dois recortes.</summary>
public static class Obras
{
    public const string SoObras = "__obras";
    public const string SoEstrutura = "__estr";
    public const string NomeDaEstrutura = "Estrutura (sem receita própria)";

    private static readonly string[] Estrutura = ["Matriz", "Escritório Central", "Equipamentos", "Manutencao de Obras"];

    public static bool EhEstrutura(string obra) => Estrutura.Contains(obra);

    public static bool Passa(string obra, string? filtro) => filtro switch
    {
        null => true,
        SoObras => !EhEstrutura(obra),
        SoEstrutura => EhEstrutura(obra),
        _ => obra == filtro,
    };
}
