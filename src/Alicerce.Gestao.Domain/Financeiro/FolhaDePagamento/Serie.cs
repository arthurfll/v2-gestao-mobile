namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Camada do gráfico principal e opção do filtro "Tipo".</summary>
public sealed record Serie(string Chave, string Nome, IReadOnlyList<string> Categorias)
{
    public const string DecimoFeriasPlr = "NR";
    public const string Encargos = "ENC";

    public static IReadOnlyList<Serie> Todas { get; } =
    [
        new(FolhaDePagamento.Categorias.SalarioDeObra, "Salário de obra", [FolhaDePagamento.Categorias.SalarioDeObra]),
        new(FolhaDePagamento.Categorias.Terceirizado, "Terceirizados na folha", [FolhaDePagamento.Categorias.Terceirizado]),
        new(FolhaDePagamento.Categorias.SalarioDoEscritorio, "Salário do escritório", [FolhaDePagamento.Categorias.SalarioDoEscritorio]),
        new(DecimoFeriasPlr, "13º, férias e PLR", [FolhaDePagamento.Categorias.DecimoEFerias, FolhaDePagamento.Categorias.Plr]),
        new(FolhaDePagamento.Categorias.Rescisao, "Rescisões", [FolhaDePagamento.Categorias.Rescisao]),
        new(Encargos, "Encargos (INSS, FGTS)", [FolhaDePagamento.Categorias.Inss, FolhaDePagamento.Categorias.Fgts]),
    ];
}
