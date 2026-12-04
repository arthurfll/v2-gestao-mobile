using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>O tipo de análise e o período escolhidos sobre o modelo.</summary>
/// <param name="de">Só no período livre.</param>
/// <param name="ate">Só no período livre.</param>
public sealed class RecorteDoResultado(
    ModeloDoResultado modelo, TipoDeAnalise tipo, TipoDePeriodo periodo, DateOnly de, DateOnly ate)
{
    public ModeloDoResultado Modelo => modelo;

    public TipoDeAnalise Tipo => tipo;

    public TipoDePeriodo Periodo => periodo;

    public bool Economica => tipo == TipoDeAnalise.Economica;

    /// <summary>Último mês considerado no tipo de análise.</summary>
    public DateOnly Fim => Economica ? modelo.UltimoMesEconomico : modelo.UltimoMes;

    public (DateOnly De, DateOnly Ate) Janela
    {
        get
        {
            var anterior = modelo.Ano - 1;
            return periodo switch
            {
                TipoDePeriodo.Ano => (new(modelo.Ano, 1, 1), Fim),
                TipoDePeriodo.AnoAnterior => (new(anterior, 1, 1), new(anterior, 12, 1)),
                TipoDePeriodo.DozeMeses => (Fim.AddMonths(-11), Fim),
                TipoDePeriodo.Livre => (de, ate),
                _ => (ModeloDoResultado.Inicio, Fim),
            };
        }
    }

    /// <summary>No ano corrente, o mesmo intervalo do ano anterior; nos outros períodos não há comparação.</summary>
    public Func<DateOnly, bool>? PeriodoAnterior
    {
        get
        {
            if (periodo != TipoDePeriodo.Ano)
            {
                return null;
            }

            var inicio = new DateOnly(modelo.Ano - 1, 1, 1);
            var fim = new DateOnly(modelo.Ano - 1, Fim.Month, 1);
            return m => m >= inicio && m <= fim;
        }
    }

    public IEnumerable<ContratoNoResultado> Ativos => modelo.Contratos.Where(k => k.Ativo);

    /// <summary>Com uma obra aberta e "toda a obra", o gráfico começa no primeiro mês dela.</summary>
    public (DateOnly De, DateOnly Ate) JanelaDaObra(int contrato)
    {
        var (inicio, fim) = Janela;
        return periodo == TipoDePeriodo.Tudo && modelo.InicioDaObra(contrato) is { } primeiro && primeiro > inicio
            ? (primeiro, fim)
            : (inicio, fim);
    }

    public bool NoPeriodo(DateOnly mes)
    {
        var (inicio, fim) = Janela;
        return mes >= inicio && mes <= fim && mes >= ModeloDoResultado.Inicio && mes <= Fim;
    }

    public TaxaDoEscritorio Escritorio(Func<DateOnly, bool> noPeriodo) => modelo.Escritorio(tipo, noPeriodo);

    public decimal Receita(int contrato, Func<DateOnly, bool> noPeriodo) => modelo.Receita(tipo, contrato, noPeriodo);

    public Custos Custo(int contrato, Func<DateOnly, bool> noPeriodo) => modelo.CustoDaObra(tipo, contrato, noPeriodo);

    public BaseObra Base(int contrato, Func<DateOnly, bool> noPeriodo) => modelo.Base(tipo, contrato, noPeriodo);

    /// <summary>
    /// Obras em execução, pior primeiro; as sem nenhum lançamento no período saem da lista e vão para
    /// <paramref name="semLancamento"/>.
    /// </summary>
    public IReadOnlyList<LinhaDaObra> EmExecucao(Func<DateOnly, bool> noPeriodo, ICollection<string>? semLancamento = null)
    {
        var taxa = Escritorio(noPeriodo).Taxa;
        var linhas = new List<LinhaDaObra>();
        foreach (var k in Ativos)
        {
            var linha = Linha(k, noPeriodo, taxa);
            if (linha.Receita == 0 && linha.Custos.Total == 0)
            {
                semLancamento?.Add(k.Nome);
            }
            else
            {
                linhas.Add(linha);
            }
        }

        return [.. linhas.Order(Comparer<LinhaDaObra>.Create((a, b) => RegrasDoResultado.CompararMargem(a.Margem, b.Margem)))];
    }

    /// <summary>Contratos finalizados ou suspensos: quem tem mais a receber primeiro, depois o pior resultado.</summary>
    public IReadOnlyList<(LinhaDaObra Linha, decimal AReceber)> Finalizadas()
    {
        var taxa = Escritorio(NoPeriodo).Taxa;
        return [.. modelo.Contratos.Where(k => !k.Ativo)
            .Select(k => (Linha: Linha(k, NoPeriodo, taxa), AReceber: modelo.AReceber(k.Id)))
            .Where(o => o.Linha.Receita != 0 || o.Linha.Custos.Total != 0 || o.AReceber != 0)
            .OrderByDescending(o => o.AReceber)
            .ThenBy(o => o.Linha.Resultado)];
    }

    public LinhaDaObra Linha(ContratoNoResultado k, Func<DateOnly, bool> noPeriodo, decimal taxaDoEscritorio)
    {
        var receita = Receita(k.Id, noPeriodo);
        var custos = Custo(k.Id, noPeriodo);
        var resultado = receita - custos.Total;
        var baseDoPeriodo = Base(k.Id, noPeriodo);
        var ultimoDaJanela = Janela.Ate;
        var corte = ultimoDaJanela.AddMonths(-3);
        bool Ultimos3(DateOnly m) => m > corte && m <= ultimoDaJanela && noPeriodo(m);
        var resultado3 = Receita(k.Id, Ultimos3) - Custo(k.Id, Ultimos3).Total;
        var base3 = Base(k.Id, Ultimos3);
        var tresMeses = Enumerable.Range(0, 3).All(i =>
        {
            var mes = ultimoDaJanela.AddMonths(-i);
            return Receita(k.Id, m => m == mes && noPeriodo(m)) > 0;
        });
        var medido = modelo.TodasAsMedicoes(k.Id).Where(m => !m.Reajuste).Sum(m => m.Valor);
        decimal? sobreABase = baseDoPeriodo.BaseDoPercentual > 0 ? resultado / baseDoPeriodo.BaseDoPercentual : null;
        var margem = baseDoPeriodo.Margem(resultado);
        return new()
        {
            Contrato = k,
            Receita = receita,
            Custos = custos,
            Base = baseDoPeriodo,
            BaseDosUltimos3 = base3,
            Margem = margem,
            MargemDepoisDoEscritorio = margem is not null && modelo.VeEscritorio
                ? (resultado - (receita * taxaDoEscritorio)) / baseDoPeriodo.BaseDoPercentual
                : null,
            ResultadoDosUltimos3 = resultado3,
            MargemDosUltimos3 = tresMeses ? base3.Margem(resultado3) : null,
            Executado = k.Valor != 0 ? medido / k.Valor : null,
            MedidoSemReajustes = medido,
            Avisos = Avisos(k, receita, custos, sobreABase, medido),
        };
    }

    private IReadOnlyList<AvisoDaObra> Avisos(
        ContratoNoResultado k, decimal receita, Custos custos, decimal? margem, decimal medido)
    {
        var avisos = new List<AvisoDaObra>();
        if (Economica)
        {
            AvisosDaEconomica(avisos, receita, custos, margem);
        }

        if (k.Valor != 0 && medido > k.Valor * 1.005m)
        {
            avisos.Add(new(
                "acima do contrato",
                $"Medido {TextoDoResultado.Mi(medido)} passa do contrato + aditivos ({TextoDoResultado.Mi(k.Valor)}): confira os aditivos cadastrados.",
                false, 1));
        }

        var ultima = modelo.UltimaMedicao(k.Id);
        if (k.Ativo && ultima is { } u && ModeloDoResultado.MesesEntre(u, modelo.UltimoMes) is >= 3 and var parada)
        {
            avisos.Add(new(
                $"sem medir há {parada} meses",
                $"Última medição em {Texto.Mes(u)}. Confirme se a obra ainda está em execução.",
                false, 2));
        }

        if (k.Ativo && ultima is null)
        {
            avisos.Add(new("nunca mediu", "A obra nunca mediu. Confirme a situação do contrato.", false, 2));
        }

        return [.. avisos.OrderByDescending(a => a.Gravidade)];
    }

    private static void AvisosDaEconomica(List<AvisoDaObra> avisos, decimal receita, Custos custos, decimal? margem)
    {
        if (receita <= 0 && custos.Total > 0)
        {
            avisos.Add(new("gastou sem medir", $"Gastou {TextoDoResultado.Mi(custos.Total)} sem nenhuma medição no período.", true, 3));
        }

        if (margem > 0.45m)
        {
            avisos.Add(new(
                "margem alta",
                $"Margem de {TextoDoResultado.Pct(margem)} é alta demais para obra pública: provavelmente há custo lançado em outro centro ou ainda como adiantamento.",
                true, 3));
        }

        if (custos.Adiantamento > 0.05m * Math.Max(custos.Total, 1))
        {
            avisos.Add(new(
                "adiantamento",
                $"{TextoDoResultado.Mi(custos.Adiantamento)} de adiantamento a fornecedor ainda não virou custo (vai entrar quando a nota chegar).",
                true, 3));
        }

        if (custos.ImpostoProvisionado > 1000)
        {
            avisos.Add(new(
                "imposto estimado",
                $"Pós-faturamento (PIS, COFINS, CSLL, IRPJ): {TextoDoResultado.Mi(custos.ImpostoLancado)} lançados nas notas; o custo soma {TextoDoResultado.Mi(custos.ImpostoProvisionado)} estimados ({ModeloDoResultado.TextoDoPosFaturamento} do medido) para as medições cujas notas ainda não têm esses impostos no ERP.",
                false, 0));
        }

        if (custos.RetidoPelaRegra > 1000)
        {
            avisos.Add(new(
                "retenção a informar",
                $"{TextoDoResultado.Mi(custos.RetidoPelaRegra)} de imposto retido calculado pela regra da obra: a retenção ainda não foi informada na medição (Lançamentos › Medições).",
                false, 0));
        }
    }
}
