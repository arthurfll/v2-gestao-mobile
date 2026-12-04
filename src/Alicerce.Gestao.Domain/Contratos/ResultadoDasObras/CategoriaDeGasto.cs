namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>As categorias de "Em que se gastou", na ordem fixa da web (<c>CAT</c>, resultado/desenho.ts).</summary>
public sealed record CategoriaDeGasto(string Chave, string Nome)
{
    public const string Insumos = "INSUMOS";
    public const string MaoDeObra = "MAO DE OBRA";
    public const string Equipamentos = "EQUIPAMENTOS";
    public const string Proprio = "PROPRIO";
    public const string Terceiros = "SUBEMPREITEIROS";
    public const string Impostos = "IMPOSTOS E TAXAS";
    public const string Outras = "OUTRAS DESPESAS";

    // Fora do custo da obra.
    public const string Financeiro = "FINANCEIRO";
    public const string Investimento = "INVESTIMENTO";
    public const string Adiantamento = "ADIANT";
    public const string Retirada = "RETIRADA";

    public static IReadOnlyList<CategoriaDeGasto> Todas { get; } =
    [
        new(Insumos, "Insumos"),
        new(MaoDeObra, "Mão de obra"),
        new(Equipamentos, "Equipamentos (locação)"),
        new(Proprio, "Equipamento próprio"),
        new(Terceiros, "Terceiros"),
        new(Impostos, "Impostos"),
        new(Outras, "Outras"),
    ];

    /// <summary>Na Financeira o equipamento próprio não se separa: o pago não diz de quem é a máquina.</summary>
    public static IEnumerable<CategoriaDeGasto> De(TipoDeAnalise tipo) =>
        tipo == TipoDeAnalise.Economica ? Todas : Todas.Where(c => c.Chave != Proprio);
}
