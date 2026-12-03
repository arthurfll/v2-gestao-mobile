namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Os ramos que as três visões da matriz têm em comum.</summary>
internal static class Ramos
{
    public const string SemClassificacao = "(sem subgrupo)";

    public static IEnumerable<IGrouping<string, T>> Por<T>(IEnumerable<T> itens, Func<T, string> chave) =>
        itens.GroupBy(chave, StringComparer.Ordinal);

    public static IReadOnlyList<NoDaMatriz> Grupos(ModeloDoFluxo modelo, IReadOnlyList<Saida> saidas, string id, int nivel, bool abrem) =>
    [
        .. Por(saidas, s => s.Grupo).Select(g =>
        {
            var doGrupo = g.ToList();
            var proprio = id + "|" + g.Key;
            return new NoDaMatriz
            {
                Id = proprio, Rotulo = g.Key, Nivel = nivel, Tipo = TipoDeNo.Saidas, Saidas = doGrupo,
                Filhos = abrem ? () => Subgrupos(modelo, doGrupo, proprio) : null,
            };
        }),
    ];

    private static List<NoDaMatriz> Subgrupos(ModeloDoFluxo modelo, IReadOnlyList<Saida> saidas, string id) =>
    [
        .. Por(saidas, s => s.Subgrupo.Length == 0 ? SemClassificacao : s.Subgrupo).Select(g =>
        {
            var doSubgrupo = g.ToList();
            var proprio = id + "|" + g.Key;
            return new NoDaMatriz
            {
                Id = proprio, Rotulo = g.Key, Nivel = 3, Tipo = TipoDeNo.Saidas, Saidas = doSubgrupo,
                Filhos = () =>
                [
                    .. Por(doSubgrupo, s => s.Beneficiario).Select(b => new NoDaMatriz
                    {
                        Id = proprio + "|" + b.Key, Rotulo = modelo.Nome(b.Key), Beneficiario = b.Key, Nivel = 4,
                        Tipo = TipoDeNo.Saidas, Saidas = [.. b],
                    }),
                ],
            };
        }),
    ];
}
