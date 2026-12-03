using System.Globalization;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>A matriz de detalhamento: colunas, árvore e linhas à vista.</summary>
public sealed class MatrizDoFluxo
{
    public const int BeneficiariosNaTela = 200;
    private const int FilhosDoNivel3 = 20;

    private readonly AnaliseDoFluxo _analise;

    public MatrizDoFluxo(AnaliseDoFluxo analise)
    {
        _analise = analise;
        var estado = analise.Estado;
        var mesesDoPeriodo = estado.Ano is null ? [] : Meses(analise.Periodo);
        MesesDisponiveis = [.. mesesDoPeriodo.Select(c => c.Mes)];
        // Mês escolhido fora do período deixa de valer.
        Mes = estado.MesDetalhado is { } m && MesesDisponiveis.Contains(m) ? m : null;
        if (Mes is { } mes)
        {
            Colunas = Semanas(mes);
            Periodo = new(Colunas[0].De, Colunas[^1].Ate, Texto.Mes(mes) + (mes == Modelo.MesCorrente ? "*" : string.Empty));
        }
        else
        {
            Periodo = analise.Periodo;
            Colunas = estado.Ano is null ? Anos() : mesesDoPeriodo;
        }

        Anterior = AnaliseDoFluxo.AntesDe(Periodo);
        var topo = Arvore();
        Topo = estado.Modo switch
        {
            ModoDaMatriz.Beneficiario => [.. topo.OrderByDescending(n => n.Valor(Periodo))],
            ModoDaMatriz.Obra => [.. topo.OrderByDescending(n => Math.Abs(n.Valor(Periodo)))],
            _ => topo,
        };
    }

    private ModeloDoFluxo Modelo => _analise.Modelo;

    /// <summary>Meses que podem ser abertos por semana.</summary>
    public IReadOnlyList<DateOnly> MesesDisponiveis { get; }

    /// <summary>O mês aberto por semana, se houver.</summary>
    public DateOnly? Mes { get; }

    public IReadOnlyList<ColunaDaMatriz> Colunas { get; }

    public Intervalo Periodo { get; }

    public Intervalo? Anterior { get; }

    public IReadOnlyList<NoDaMatriz> Topo { get; }

    public ColunaDaMatriz ColunaTotal => new(TipoDeColuna.Periodo, Periodo.De, Periodo.Ate, "Total", Periodo.Rotulo);

    /// <summary>Beneficiários que ficaram de fora da lista (só os maiores aparecem).</summary>
    public int BeneficiariosFora =>
        _analise.Estado.Modo == ModoDaMatriz.Beneficiario ? Math.Max(0, Topo.Count - BeneficiariosNaTela) : 0;

    /// <summary>Resultado do período só na visão por natureza sem filtro de despesa.</summary>
    public bool TemResultado => !_analise.Estado.FiltroDeDespesa && _analise.Estado.Modo == ModoDaMatriz.Natureza;

    // Todas as entradas (inclusive a captação, linha própria) menos todas as saídas: igual ao cartão (13/10/2026).
    public decimal Resultado(DateOnly de, DateOnly ate) =>
        Topo.Where(n => n.Tipo == TipoDeNo.Entradas && !n.Calculada).Sum(n => n.Valor(de, ate))
        - Topo.Where(n => n.Tipo == TipoDeNo.Saidas && !n.Calculada).Sum(n => n.Valor(de, ate));

    public IReadOnlyList<LinhaDaMatriz> Linhas()
    {
        var linhas = new List<LinhaDaMatriz>();
        foreach (var no in _analise.Estado.Modo == ModoDaMatriz.Beneficiario ? Topo.Take(BeneficiariosNaTela) : Topo)
        {
            Juntar(linhas, no, null);
        }

        return linhas;
    }

    /// <summary>A mesma coluna um ano antes, quando é mês ou semana e o ano está na base.</summary>
    public decimal? NoAnoAnterior(NoDaMatriz no, ColunaDaMatriz coluna) =>
        coluna.Tipo is TipoDeColuna.Mes or TipoDeColuna.Semana && Modelo.Anos.Contains(coluna.De.Year - 1)
            ? no.Valor(ModeloDoFluxo.AnoAnterior(coluna.De), ModeloDoFluxo.AnoAnterior(coluna.Ate))
            : null;

    private void Juntar(List<LinhaDaMatriz> linhas, NoDaMatriz no, decimal? doBloco)
    {
        var estado = _analise.Estado;
        var aberta = no.Filhos is not null && (estado.Abertas.Contains(no.Id) || no.Nivel < estado.Nivel);
        linhas.Add(new(no, aberta, doBloco));
        if (!aberta)
        {
            return;
        }

        var filhos = no.Filhos!().OrderByDescending(f => Math.Abs(f.Valor(Periodo))).ToList();
        var limite = no.Nivel == 3 ? FilhosDoNivel3 : int.MaxValue;
        var escondidos = filhos.Count > limite && !estado.Abertas.Contains(no.Id + "+") ? filhos.Count - limite : 0;
        var abaixo = no.Nivel == 1 ? no.Valor(Periodo) : doBloco;
        foreach (var filho in escondidos > 0 ? filhos.Take(limite) : filhos)
        {
            Juntar(linhas, filho, abaixo);
        }

        if (escondidos > 0)
        {
            linhas.Add(new(no, false, null, escondidos));
        }
    }

    private List<ColunaDaMatriz> Anos() =>
    [
        .. Modelo.Anos.Select(a =>
        {
            var ano = a.ToString(CultureInfo.InvariantCulture);
            return new ColunaDaMatriz(
                TipoDeColuna.Ano, new(a, 1, 1), a == Modelo.Hoje.Year ? Modelo.Hoje : new(a, 12, 31),
                ano + (a == Modelo.Hoje.Year ? "*" : string.Empty), ano);
        }),
    ];

    private List<ColunaDaMatriz> Meses(Intervalo periodo)
    {
        var colunas = new List<ColunaDaMatriz>();
        for (var mes = new DateOnly(periodo.De.Year, periodo.De.Month, 1); mes <= periodo.Ate; mes = mes.AddMonths(1))
        {
            var de = mes < periodo.De ? periodo.De : mes;
            var fim = ModeloDoFluxo.UltimoDia(mes);
            colunas.Add(new(
                TipoDeColuna.Mes, de, fim > periodo.Ate ? periodo.Ate : fim,
                Texto.Mes(mes)[..3] + (mes == Modelo.MesCorrente ? "*" : string.Empty), Texto.Mes(mes)));
        }

        return colunas;
    }

    // Semanas de segunda a domingo, cortadas no mês e em hoje.
    private List<ColunaDaMatriz> Semanas(DateOnly mes)
    {
        var fim = ModeloDoFluxo.UltimoDia(mes);
        if (fim > Modelo.Hoje)
        {
            fim = Modelo.Hoje;
        }

        var semanas = new List<ColunaDaMatriz>();
        for (var de = mes; de <= fim;)
        {
            var domingo = de.AddDays((7 - (int)de.DayOfWeek) % 7);
            var ate = domingo > fim ? fim : domingo;
            var numero = semanas.Count + 1;
            semanas.Add(new(
                TipoDeColuna.Semana, de, ate, $"sem {numero} · {de.Day:00}–{ate.Day:00}",
                $"{Texto.Mes(mes)} · semana {numero} ({Formatos.Dia(de)} a {Formatos.Dia(ate)})"));
            de = ate.AddDays(1);
        }

        return semanas;
    }

    private IReadOnlyList<NoDaMatriz> Arvore() => _analise.Estado.Modo switch
    {
        ModoDaMatriz.Beneficiario => ArvoreDeBeneficiarios.Montar(_analise),
        ModoDaMatriz.Obra => ArvoreDeObras.Montar(_analise),
        _ => ArvoreDeNatureza.Montar(_analise),
    };
}
