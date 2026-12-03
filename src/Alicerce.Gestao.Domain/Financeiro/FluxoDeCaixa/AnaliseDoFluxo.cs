using System.Globalization;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>O Fluxo de caixa para um estado de filtros (porte de frontend/src/paginas/fluxo/desenho.ts).</summary>
public sealed class AnaliseDoFluxo
{
    public AnaliseDoFluxo(ModeloDoFluxo modelo, EstadoDoFluxo estado)
    {
        Modelo = modelo;
        Estado = estado;
        Saidas =
        [
            .. modelo.Dados.Saidas.Where(s => (estado.Erp is null || s.Erp == estado.Erp) && Obras.Passa(s.Obra, estado.Obra)
                && (estado.Tipo is null || s.Tipo == estado.Tipo) && (estado.Grupo is null || s.Grupo == estado.Grupo)
                && (estado.Beneficiario is null || s.Beneficiario == estado.Beneficiario)),
        ];
        // Com filtro de despesa as entradas saem da tela: não há como atribuí-las ao gasto escolhido.
        Entradas = estado.FiltroDeDespesa
            ? []
            : [.. modelo.Dados.Entradas.Where(e => (estado.Erp is null || e.Erp == estado.Erp) && Obras.Passa(e.Centro, estado.Obra))];
        Periodo = CalcularPeriodo();
        Anterior = AntesDe(Periodo);
    }

    public ModeloDoFluxo Modelo { get; }

    public EstadoDoFluxo Estado { get; }

    /// <summary>Saídas que passam nos filtros, em qualquer data.</summary>
    public IReadOnlyList<Saida> Saidas { get; }

    public IReadOnlyList<Entrada> Entradas { get; }

    public Intervalo Periodo { get; }

    /// <summary>As mesmas datas do ano anterior; nulo antes do começo da base.</summary>
    public Intervalo? Anterior { get; }

    private DateOnly Hoje => Modelo.Hoje;

    public static Intervalo? AntesDe(Intervalo periodo)
    {
        var de = ModeloDoFluxo.AnoAnterior(periodo.De);
        return de >= ModeloDoFluxo.Inicio ? new(de, ModeloDoFluxo.AnoAnterior(periodo.Ate), periodo.Rotulo) : null;
    }

    public TotaisDoPeriodo Totais(Intervalo periodo)
    {
        var entradas = Entradas.Where(e => periodo.Contem(e.Data)).ToList();
        var saidas = Saidas.Where(s => periodo.Contem(s.Data)).ToList();
        return new(
            entradas.Sum(e => e.Valor),
            saidas.Sum(s => s.Valor),
            entradas.Where(e => e.Tipo == TiposDeEntrada.Obra).Sum(e => e.Valor),
            saidas.Where(s => BlocosDeSaida.De(s) == BlocoDeSaida.Operacional).Sum(s => s.Valor),
            entradas.Where(e => e.Tipo == TiposDeEntrada.Emprestimo).Sum(e => e.Valor));
    }

    /// <summary>Os meses do gráfico: os doze do ano ou todos desde jan/25.</summary>
    public IReadOnlyList<MesDoFluxo> Meses()
    {
        var meses = Estado.Ano is { } ano
            ? Enumerable.Range(1, 12).Select(m => new DateOnly(ano, m, 1))
            : Modelo.Meses();
        var entradas = Entradas.ToLookup(e => PrimeiroDia(e.Data));
        var saidas = Saidas.ToLookup(s => PrimeiroDia(s.Data));
        MesDoFluxo Somar(DateOnly mes)
        {
            var blocos = new decimal[BlocosDeSaida.Todos.Count];
            foreach (var s in saidas[mes])
            {
                blocos[(int)BlocosDeSaida.De(s)] += s.Valor;
            }

            return new(mes, entradas[mes].Sum(e => e.Valor), blocos);
        }

        return [.. meses.Select(m => Estado.CompararAnoAnterior ? Somar(m) with { Anterior = Somar(m.AddYears(-1)) } : Somar(m))];
    }

    public AcumuladoNoAno Acumulado()
    {
        var ano = Estado.Ano ?? Hoje.Year;
        IReadOnlyList<decimal> Serie(int a)
        {
            var acumulado = 0m;
            var serie = new List<decimal>();
            foreach (var mes in Enumerable.Range(1, 12).Select(m => new DateOnly(a, m, 1)).TakeWhile(m => m <= Modelo.MesCorrente))
            {
                var entradas = Entradas.Where(e => PrimeiroDia(e.Data) == mes
                    && (!Estado.AcumuladoOperacional || e.Tipo == TiposDeEntrada.Obra)).Sum(e => e.Valor);
                var saidas = Saidas.Where(s => PrimeiroDia(s.Data) == mes
                    && (!Estado.AcumuladoOperacional || BlocosDeSaida.De(s) == BlocoDeSaida.Operacional)).Sum(s => s.Valor);
                acumulado += entradas - saidas;
                serie.Add(acumulado);
            }

            return serie;
        }

        return new(ano, Serie(ano), Modelo.Anos.Contains(ano - 1) ? Serie(ano - 1) : []);
    }

    private static DateOnly PrimeiroDia(DateOnly data) => new(data.Year, data.Month, 1);

    private Intervalo CalcularPeriodo()
    {
        if (Estado.Ano is not { } ano)
        {
            return new(ModeloDoFluxo.Inicio, Hoje, "jan/25 a hoje");
        }

        var inicio = new DateOnly(ano, 1, 1);
        var fim = ano == Hoje.Year ? Hoje : new DateOnly(ano, 12, 31);
        var p = Estado.Periodo;
        DateOnly AteHoje(DateOnly data) => data > Hoje ? Hoje : data;
        switch (p.Tipo)
        {
            case TipoDePeriodo.Mes:
                var mes = new DateOnly(ano, p.Numero, 1);
                return new(mes, AteHoje(ModeloDoFluxo.UltimoDia(mes)), Texto.Mes(mes) + (mes == Modelo.MesCorrente ? "*" : string.Empty));
            case TipoDePeriodo.Trimestre:
                var primeiro = new DateOnly(ano, ((p.Numero - 1) * 3) + 1, 1);
                return new(primeiro, AteHoje(ModeloDoFluxo.UltimoDia(primeiro.AddMonths(2))), $"{p.Numero}º trim/{ano % 100:00}");
            case TipoDePeriodo.Livre:
                var de = p.De ?? inicio;
                var ate = p.Ate ?? fim;
                return new(de, ate, $"{Formatos.DiaComAno(de)} a {Formatos.DiaComAno(ate)}");
            default:
                return new(inicio, fim, ano.ToString(CultureInfo.InvariantCulture)
                    + (ano == Hoje.Year ? " até " + Formatos.Dia(Hoje) : string.Empty));
        }
    }
}
