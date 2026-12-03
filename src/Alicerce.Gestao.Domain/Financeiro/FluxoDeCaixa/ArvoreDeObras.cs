namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

internal static class ArvoreDeObras
{
    public static IReadOnlyList<NoDaMatriz> Montar(AnaliseDoFluxo analise)
    {
        static string Obra(string nome) => Obras.EhEstrutura(nome) ? Obras.NomeDaEstrutura : nome;

        var saidas = analise.Saidas.ToLookup(s => Obra(s.Obra), StringComparer.Ordinal);
        var entradas = analise.Entradas.ToLookup(e => Obra(e.Centro), StringComparer.Ordinal);
        var nomes = analise.Saidas.Select(s => Obra(s.Obra)).Concat(analise.Entradas.Select(e => Obra(e.Centro)))
            .Distinct(StringComparer.Ordinal);
        return
        [
            .. nomes.Select(nome =>
            {
                List<Saida> s = [.. saidas[nome]];
                List<Entrada> e = [.. entradas[nome]];
                var id = "O|" + nome;
                return new NoDaMatriz
                {
                    Id = id, Rotulo = nome, Nivel = 1, Tipo = TipoDeNo.Resultado, Saidas = s, Entradas = e,
                    Filhos = () => Partes(analise.Modelo, id, s, e),
                };
            }),
        ];
    }

    private static List<NoDaMatriz> Partes(ModeloDoFluxo modelo, string id, IReadOnlyList<Saida> saidas, IReadOnlyList<Entrada> entradas)
    {
        var partes = new List<NoDaMatriz>();
        if (entradas.Count > 0)
        {
            partes.Add(new() { Id = id + "|E", Rotulo = "(+) Entradas", Nivel = 2, Tipo = TipoDeNo.Entradas, Entradas = entradas });
        }

        foreach (var bloco in BlocosDeSaida.Todos)
        {
            var doBloco = saidas.Where(s => BlocosDeSaida.De(s) == bloco).ToList();
            if (doBloco.Count == 0)
            {
                continue;
            }

            var proprio = id + "|" + bloco;
            partes.Add(new()
            {
                Id = proprio,
                Rotulo = "(−) " + BlocosDeSaida.Nome(bloco).ToLowerInvariant(),
                Nivel = 2,
                Tipo = TipoDeNo.Saidas,
                Saidas = doBloco,
                Filhos = () => Ramos.Grupos(modelo, doBloco, proprio, 3, false),
            });
        }

        return partes;
    }
}
