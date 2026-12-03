using System.Globalization;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>A Agenda de pagamentos para um estado de filtros (porte de frontend/src/paginas/contaspagar/desenho.ts).</summary>
public sealed class AnaliseDaAgenda
{
    private readonly ModeloDasContasAPagar _modelo;

    public AnaliseDaAgenda(ModeloDasContasAPagar modelo, EstadoDaAgenda estado)
    {
        _modelo = modelo;
        Estado = estado;
        var f = estado.Filtros;
        Resumos = Agrupamento.ResumirAgenda(modelo.Titulos, f.Busca, f.Minimo, f.Maximo, x =>
            (f.Erp is null || x.Titulo.Erp == f.Erp)
            && (f.Obra is null || x.Titulo.Obra == f.Obra)
            && (f.Grupo is null || GruposDeTitulo.Nome(x.Titulo.Grupo) == f.Grupo)
            && (f.Subgrupo is null || x.Titulo.Subgrupo == f.Subgrupo)
            && (f.Credor is null || x.Credor == f.Credor)
            && (f.Prioridade is null || x.Prioridade == f.Prioridade));
        Base = [.. Resumos.SelectMany(r => r.Linhas)];
        DoPeriodo = DaBaseNoPeriodo(estado.Periodo);
        Selecionados = [.. DoPeriodo.Where(x => NoDiaEscolhido(x.Titulo.Vencimento))];
    }

    public EstadoDaAgenda Estado { get; }

    public IReadOnlyList<ResumoDaAgenda<TituloClassificado>> Resumos { get; }

    /// <summary>Linhas que passaram nos filtros da barra, em qualquer período.</summary>
    public IReadOnlyList<TituloClassificado> Base { get; }

    /// <summary>Linhas do período, para o gráfico.</summary>
    public IReadOnlyList<TituloClassificado> DoPeriodo { get; }

    /// <summary>Linhas do período e da barra escolhida.</summary>
    public IReadOnlyList<TituloClassificado> Selecionados { get; }

    private DateOnly Hoje => _modelo.Hoje;

    public static DateOnly ProximoDiaUtil(DateOnly data) => data.DayOfWeek switch
    {
        DayOfWeek.Saturday => data.AddDays(2),
        DayOfWeek.Sunday => data.AddDays(1),
        _ => data,
    };

    /// <summary>O dia em que a conta aparece: o do vencimento ou o próximo útil.</summary>
    public DateOnly Dia(DateOnly vencimento) => Estado.DiaUtil ? ProximoDiaUtil(vencimento) : vencimento;

    public bool NoPeriodo(DateOnly vencimento, string periodo) => periodo switch
    {
        Periodos.Vencidos => vencimento < Hoje,
        Periodos.Hoje => Dia(vencimento) == Hoje,
        Periodos.Amanha => Dia(vencimento) == Hoje.AddDays(1),
        Periodos.SeteDias => vencimento >= Hoje && vencimento < Hoje.AddDays(7),
        Periodos.TrintaDias => vencimento >= Hoje && vencimento < Hoje.AddDays(30),
        Periodos.Livre => (Estado.De is not { } de || vencimento >= de) && (Estado.Ate is not { } ate || vencimento <= ate),
        _ => true,
    };

    public IReadOnlyList<TituloClassificado> DaBaseNoPeriodo(string periodo) =>
        [.. Base.Where(x => NoPeriodo(x.Titulo.Vencimento, periodo))];

    /// <summary>Faixa de atraso: 0 até 7 dias, 1 de 8 a 30, 2 de 31 a 90, 3 mais de 90.</summary>
    public int FaixaDeAtraso(DateOnly vencimento) => (Hoje.DayNumber - vencimento.DayNumber) switch
    {
        > 90 => 3,
        > 30 => 2,
        > 7 => 1,
        _ => 0,
    };

    public static IReadOnlyList<decimal> PorPrioridade(IEnumerable<TituloClassificado> linhas)
    {
        var partes = new decimal[Prioridades.Todas.Count];
        foreach (var x in linhas)
        {
            partes[Prioridades.Posicao(x.Prioridade)] += x.Titulo.Valor;
        }

        return partes;
    }

    /// <summary>"Quanto vence": por dia até 35 dias de vão, por semana até 130, senão por mês.</summary>
    public (IReadOnlyList<Balde> Baldes, UnidadeDoBalde Unidade) Baldes()
    {
        if (DoPeriodo.Count == 0)
        {
            return ([], UnidadeDoBalde.Dia);
        }

        var dias = DoPeriodo.Select(x => Dia(x.Titulo.Vencimento)).ToList();
        var vao = dias.Max().DayNumber - dias.Min().DayNumber;
        var unidade = vao <= 35 ? UnidadeDoBalde.Dia : vao <= 130 ? UnidadeDoBalde.Semana : UnidadeDoBalde.Mes;
        DateOnly Chave(DateOnly d) => unidade switch
        {
            UnidadeDoBalde.Dia => d,
            UnidadeDoBalde.Semana => d.AddDays(-(((int)d.DayOfWeek + 6) % 7)),
            _ => new(d.Year, d.Month, 1),
        };
        var grupos = DoPeriodo.GroupBy(x => Chave(Dia(x.Titulo.Vencimento))).ToDictionary(g => g.Key, g => g.ToList());
        var chaves = grupos.Keys.Order().ToList();
        if (unidade == UnidadeDoBalde.Dia)
        {
            var primeiro = chaves[0];
            chaves = [.. Enumerable.Range(0, chaves[^1].DayNumber - primeiro.DayNumber + 1).Select(primeiro.AddDays)];
        }

        return ([.. chaves.Select(k =>
        {
            var linhas = grupos.GetValueOrDefault(k) ?? [];
            var ate = unidade switch
            {
                UnidadeDoBalde.Dia => k,
                UnidadeDoBalde.Semana => k.AddDays(6),
                _ => k.AddMonths(1).AddDays(-1),
            };
            return new Balde(
                k, ate, PorPrioridade(linhas), linhas.Sum(x => x.Titulo.Valor), linhas.Count,
                linhas.Where(x => x.Titulo.Erp == Erps.G90).Sum(x => x.Titulo.Valor),
                linhas.Where(x => x.Titulo.Erp != Erps.G90).Sum(x => x.Titulo.Valor),
                [.. linhas.GroupBy(x => x.Titulo.Fornecedor, StringComparer.Ordinal)
                    .Select(g => new CredorNoValor(g.Key, g.Sum(x => x.Titulo.Valor)))
                    .OrderByDescending(c => c.Valor).Take(3)]);
        })], unidade);
    }

    /// <summary>Primeira barra em que a agenda acumulada a partir de hoje passa o caixa disponível.</summary>
    /// <returns>O índice (ou -1) e o acumulado a partir de hoje.</returns>
    public (int Indice, decimal Acumulado) PassaOCaixa(IReadOnlyList<Balde> baldes)
    {
        var acumulado = 0m;
        var indice = -1;
        for (var i = 0; i < baldes.Count; i++)
        {
            if (baldes[i].Ate < Hoje)
            {
                continue;
            }

            acumulado += baldes[i].Total;
            if (indice < 0 && _modelo.Caixa > 0 && acumulado > _modelo.Caixa)
            {
                indice = i;
            }
        }

        return (indice, acumulado);
    }

    public IReadOnlyList<CredorVencido> VencidosPorCredor(IEnumerable<TituloClassificado> linhas) =>
    [
        .. linhas.GroupBy(x => x.Credor, StringComparer.Ordinal).Select(g =>
        {
            var faixas = new decimal[4];
            foreach (var x in g)
            {
                faixas[FaixaDeAtraso(x.Titulo.Vencimento)] += x.Titulo.Valor;
            }

            return new CredorVencido(
                g.Key, faixas, g.Sum(x => x.Titulo.Valor), g.Count(),
                g.Where(x => x.Titulo.Erp == Erps.G90).Sum(x => x.Titulo.Valor),
                g.Where(x => x.Titulo.Erp != Erps.G90).Sum(x => x.Titulo.Valor));
        }).OrderByDescending(c => c.Total),
    ];

    public IReadOnlyList<ParteDoGasto> ParaOndeVai(string dimensao) =>
    [
        .. Selecionados.GroupBy(
                x => dimensao switch
                {
                    "p" => x.Prioridade,
                    "f" => x.Credor,
                    "c" => x.Titulo.Obra,
                    _ => GruposDeTitulo.Nome(x.Titulo.Grupo),
                },
                StringComparer.Ordinal)
            .Select(g => new ParteDoGasto(g.Key, PorPrioridade(g), g.Sum(x => x.Titulo.Valor)))
            .OrderByDescending(p => p.Total),
    ];

    /// <summary>Por contrato (um contrato pode ter vários centros no ERP); usa os filtros, não o período.</summary>
    public IReadOnlyList<CoberturaDaObra> Obras()
    {
        var obras = _modelo.Dados.Obras;
        var doCentro = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < obras.Count; i++)
        {
            foreach (var centro in obras[i].Centros)
            {
                doCentro[centro] = i;
            }
        }

        var deve = new decimal[obras.Count];
        var vencido = new decimal[obras.Count];
        foreach (var x in Base)
        {
            if (!x.Divida && doCentro.TryGetValue(x.Titulo.Obra, out var i))
            {
                deve[i] += x.Titulo.Valor;
                if (x.Titulo.Vencimento < Hoje)
                {
                    vencido[i] += x.Titulo.Valor;
                }
            }
        }

        return
        [
            .. obras.Select((o, i) => new CoberturaDaObra(o, deve[i], vencido[i]))
                .Where(c => c.Deve > 0).OrderByDescending(c => c.Deve),
        ];
    }

    /// <summary>
    /// As linhas da tabela: os mesmos resumos, recortados pelo período e pela barra escolhida. O vencimento já faz
    /// parte da chave do grupo, então nada é reagrupado.
    /// </summary>
    public IReadOnlyList<ResumoDaAgenda<TituloClassificado>> Tabela()
    {
        var ordem = Estado.Ordem;
        var comparador = Comparer<ResumoDaAgenda<TituloClassificado>>.Create((a, b) =>
        {
            var pela = Ordenacao.Comparar(Campo(a.Resumo, ordem.Coluna), Campo(b.Resumo, ordem.Coluna)) * ordem.Sentido;
            if (pela != 0)
            {
                return pela;
            }

            var dia = Dia(a.Resumo.Vencimento).CompareTo(Dia(b.Resumo.Vencimento));
            return dia != 0 ? dia : b.Resumo.Valor.CompareTo(a.Resumo.Valor);
        });
        return
        [
            .. Resumos
                .Where(r => NoPeriodo(r.Resumo.Vencimento, Estado.Periodo) && NoDiaEscolhido(r.Resumo.Vencimento))
                .Order(comparador),
        ];
    }

    private bool NoDiaEscolhido(DateOnly vencimento) =>
        Estado.Dia is not { } escolhido || (Dia(vencimento) >= escolhido.De && Dia(vencimento) <= escolhido.Ate);

    private object Campo(ResumoDeTitulos r, string coluna) => coluna switch
    {
        "v" => r.Valor,
        "d" => Dia(r.Vencimento).ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture),
        "f" => r.Fornecedor,
        "c" => Texto.Apelido(r.Obra),
        "n" => r.Numero,
        "e" => Erps.Nome(r.Erp),
        _ => r.Historico,
    };
}
