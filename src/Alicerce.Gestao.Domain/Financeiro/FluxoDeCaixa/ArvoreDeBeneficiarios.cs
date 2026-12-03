namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

internal static class ArvoreDeBeneficiarios
{
    public static IReadOnlyList<NoDaMatriz> Montar(AnaliseDoFluxo analise) =>
    [
        .. Ramos.Por(analise.Saidas, s => s.Beneficiario).Select(b =>
        {
            var saidas = b.ToList();
            var id = "B|" + b.Key;
            return new NoDaMatriz
            {
                Id = id, Rotulo = analise.Modelo.Nome(b.Key), Beneficiario = b.Key, Nivel = 1, Tipo = TipoDeNo.Saidas, Saidas = saidas,
                Filhos = () => Naturezas(saidas, id),
            };
        }),
    ];

    private static List<NoDaMatriz> Naturezas(IReadOnlyList<Saida> saidas, string id) =>
    [
        .. Ramos.Por(saidas, s => s.Grupo + " › " + s.Subgrupo).Select(g =>
        {
            var daNatureza = g.ToList();
            var proprio = id + "|" + g.Key;
            return new NoDaMatriz
            {
                Id = proprio, Rotulo = g.Key, Nivel = 2, Tipo = TipoDeNo.Saidas, Saidas = daNatureza,
                Filhos = () =>
                [
                    .. Ramos.Por(daNatureza, s => s.Obra).Select(o => new NoDaMatriz
                    {
                        Id = proprio + "|" + o.Key, Rotulo = o.Key, Nivel = 3, Tipo = TipoDeNo.Saidas, Saidas = [.. o],
                    }),
                ],
            };
        }),
    ];
}
