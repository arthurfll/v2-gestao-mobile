namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

internal static class ArvoreDeNatureza
{
    public static IReadOnlyList<NoDaMatriz> Montar(AnaliseDoFluxo analise)
    {
        var captacao = analise.Entradas.Where(e => e.Tipo == TiposDeEntrada.Emprestimo).ToList();
        var blocos = BlocosDeSaida.Todos.ToDictionary(b => b, b => Bloco(analise, b));
        if (analise.Estado.FiltroDeDespesa)
        {
            return [.. blocos.Values.Where(n => n.Saidas.Count > 0)];
        }

        var operacionais = blocos[BlocoDeSaida.Operacional];
        var obras = analise.Entradas.Where(e => e.Tipo == TiposDeEntrada.Obra).ToList();
        List<NoDaMatriz> topo =
        [
            Entradas([.. analise.Entradas.Where(e => e.Tipo != TiposDeEntrada.Emprestimo)]),
            operacionais,
            new()
            {
                Id = "GER", Rotulo = "(=) GERAÇÃO OPERACIONAL", Nivel = 1, Tipo = TipoDeNo.Saidas,
                Calculo = (de, ate) => obras.Where(e => e.Data >= de && e.Data <= ate).Sum(e => e.Valor) - operacionais.Valor(de, ate),
            },
            blocos[BlocoDeSaida.Investimento],
        ];
        // A captação é dinheiro que entra, mas não é receita: fica ao lado da dívida (30/09/2026).
        if (captacao.Count > 0)
        {
            topo.Add(Captacao(captacao));
        }

        topo.Add(blocos[BlocoDeSaida.Divida]);
        topo.Add(blocos[BlocoDeSaida.Socios]);
        return topo;
    }

    private static NoDaMatriz Bloco(AnaliseDoFluxo analise, BlocoDeSaida bloco)
    {
        var saidas = analise.Saidas.Where(s => BlocosDeSaida.De(s) == bloco).ToList();
        var id = bloco.ToString();
        return new()
        {
            Id = id,
            Rotulo = "(−) " + BlocosDeSaida.Nome(bloco),
            Nivel = 1,
            Tipo = TipoDeNo.Saidas,
            Saidas = saidas,
            Filhos = () => Ramos.Grupos(analise.Modelo, saidas, id, 2, true),
        };
    }

    private static NoDaMatriz Entradas(IReadOnlyList<Entrada> entradas) => new()
    {
        Id = "E",
        Rotulo = "(+) ENTRADAS",
        Nivel = 1,
        Tipo = TipoDeNo.Entradas,
        Entradas = entradas,
        Filhos = () =>
        [
            .. Ramos.Por(entradas, e => Clientes.Chave(e.Cliente) is { Length: > 0 } c ? c
                : e.Tipo == TiposDeEntrada.Obra ? "Cliente não informado" : "Outras entradas").Select(g =>
            {
                var doCliente = g.ToList();
                var id = "E|" + g.Key;
                return new NoDaMatriz
                {
                    Id = id, Rotulo = Clientes.Nome(doCliente) ?? g.Key, Nivel = 2, Tipo = TipoDeNo.Entradas, Entradas = doCliente,
                    Filhos = () =>
                    [
                        .. Ramos.Por(doCliente, e => e.Centro.Length == 0 ? "(sem centro)" : e.Centro).Select(o => new NoDaMatriz
                        {
                            Id = id + "|" + o.Key, Rotulo = o.Key, Nivel = 3, Tipo = TipoDeNo.Entradas, Entradas = [.. o],
                        }),
                    ],
                };
            }),
        ],
    };

    private static NoDaMatriz Captacao(IReadOnlyList<Entrada> entradas) => new()
    {
        Id = "CAP",
        Rotulo = "(+) CAPTAÇÃO DE EMPRÉSTIMOS",
        Nivel = 1,
        Tipo = TipoDeNo.Entradas,
        Entradas = entradas,
        Filhos = () =>
        [
            .. Ramos.Por(entradas, e => Clientes.Chave(e.Cliente) is { Length: > 0 } c ? c : "Banco não informado").Select(g => new NoDaMatriz
            {
                Id = "CAP|" + g.Key, Rotulo = Clientes.Nome(g) ?? g.Key, Nivel = 2, Tipo = TipoDeNo.Entradas, Entradas = [.. g],
            }),
        ],
    };
}
