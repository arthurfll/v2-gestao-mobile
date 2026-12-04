namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>
/// O que o cálculo do Resultado tira dos dados antes de qualquer escolha de tela (<c>montarResultado</c>,
/// frontend/src/paginas/resultado/desenho.ts). Regras: decisão de 28/09/2026 sobre o resultado por obra. Base de custos
/// desde jan/2025, só meses fechados.
/// </summary>
public sealed class ModeloDoResultado
{
    /// <summary>
    /// Impostos pós-faturamento sobre o medido bruto (decisão do Paulo, 28/09, igual à medida "Impostos Economico" do
    /// Power BI): PIS 0,65% + COFINS 3% + IRPJ (8% × 15% + 8% × 10%) − IR retido 1,2% + CSLL (12% × 9%).
    /// </summary>
    public const decimal PosFaturamento = 0.0553m;

    public const string TextoDoPosFaturamento = "5,53%";

    /// <summary>Os custos no banco de dados começam em jan/2025.</summary>
    public static readonly DateOnly Inicio = new(2025, 1, 1);

    private static readonly HashSet<int> Nenhum = [];

    private readonly Dictionary<int, ContratoNoResultado> _contratos;
    private readonly Dictionary<int, CentroDoResultado> _centros;
    private readonly Dictionary<int, HashSet<int>> _centrosDoContrato;
    private readonly ILookup<int, LancamentoEconomico> _economico;
    private readonly ILookup<int, LancamentoPago> _pagos;
    private readonly ILookup<int, MedicaoNoResultado> _medicoes;
    private readonly ILookup<int, MedicaoNoResultado> _todasAsMedicoes;
    private readonly ILookup<DateOnly, MedicaoNoResultado> _medicoesDoMes;
    private readonly Dictionary<int, decimal> _taxaRetida = [];
    private readonly Dictionary<int, Dictionary<DateOnly, decimal>> _provisoes = [];
    private readonly Dictionary<int, DateOnly?> _inicioDaObra = [];
    private readonly Dictionary<int, DateOnly?> _ultimaMedicao = [];

    public ModeloDoResultado(DadosDoResultado dados)
    {
        Dados = dados;
        UltimoMes = new DateOnly(dados.Hoje.Year, dados.Hoje.Month, 1).AddMonths(-1);
        var meses = new List<DateOnly>();
        for (var m = Inicio; m <= UltimoMes; m = m.AddMonths(1))
        {
            meses.Add(m);
        }

        Meses = meses;
        _contratos = dados.Contratos.ToDictionary(k => k.Id);
        Contratos = [.. dados.Contratos.OrderBy(k => k.Id)];
        _centros = dados.Centros.ToDictionary(c => c.Sk);
        _centrosDoContrato = dados.Centros.Where(c => c.Contrato is not null)
            .GroupBy(c => c.Contrato!.Value)
            .ToDictionary(g => g.Key, g => g.Select(c => c.Sk).Order().ToHashSet());
        _economico = dados.Economico.ToLookup(r => r.Sk);
        _pagos = dados.Pagos.ToLookup(r => r.Sk);
        var consideradas = dados.Medicoes.Where(m => m.Mes >= Inicio).ToList();
        _medicoes = consideradas.ToLookup(m => m.Contrato);
        _todasAsMedicoes = dados.Medicoes.ToLookup(m => m.Contrato);
        _medicoesDoMes = consideradas.ToLookup(m => m.Mes);
        TodosOsCentros = [.. _economico.Select(g => g.Key).Union(_pagos.Select(g => g.Key))];

        // Econômica só até o último mês com as medições lançadas (08/10/2026): senão o custo entra sem a receita.
        var fim = UltimoMes;
        for (var i = 0; i < 3 && PoucaMedicao(fim); i++)
        {
            fim = fim.AddMonths(-1);
        }

        UltimoMesEconomico = fim;
        CalcularRetencoes(consideradas);
        foreach (var k in Contratos)
        {
            MarcarInicioEFim(k.Id);
        }
    }

    public DadosDoResultado Dados { get; }

    /// <summary>Último mês fechado.</summary>
    public DateOnly UltimoMes { get; }

    public DateOnly UltimoMesEconomico { get; }

    public IReadOnlyList<DateOnly> Meses { get; }

    /// <summary>Em ordem de id, como o navegador percorre o objeto de contratos.</summary>
    public IReadOnlyList<ContratoNoResultado> Contratos { get; }

    public IReadOnlyList<int> TodosOsCentros { get; }

    public int Ano => UltimoMes.Year;

    public bool VeEscritorio => !Dados.Restrito;

    public static int MesesEntre(DateOnly de, DateOnly ate) => ((ate.Year - de.Year) * 12) + ate.Month - de.Month;

    public ContratoNoResultado? Contrato(int id) => _contratos.GetValueOrDefault(id);

    public IReadOnlySet<int> CentrosDe(int contrato) => _centrosDoContrato.GetValueOrDefault(contrato) ?? Nenhum;

    /// <summary>Centro que a lista não conhece conta como obra.</summary>
    public TipoDeCentro Tipo(int sk) => _centros.GetValueOrDefault(sk)?.Tipo ?? TipoDeCentro.Obra;

    public IEnumerable<MedicaoNoResultado> Medicoes(int contrato, Func<DateOnly, bool> noPeriodo) =>
        _medicoes[contrato].Where(m => noPeriodo(m.Mes));

    public decimal Medido(int contrato, Func<DateOnly, bool> noPeriodo) => Medicoes(contrato, noPeriodo).Sum(m => m.Valor);

    /// <summary>Todas as medições do contrato, inclusive as anteriores a jan/25.</summary>
    public IEnumerable<MedicaoNoResultado> TodasAsMedicoes(int contrato) => _todasAsMedicoes[contrato];

    public decimal AReceber(int contrato) => TodasAsMedicoes(contrato).Sum(m => m.AReceber);

    public DateOnly? UltimaMedicao(int contrato) => _ultimaMedicao.GetValueOrDefault(contrato);

    /// <summary>O que vier primeiro entre a 1ª medição e o mês em que o custo acumulado passa de 1% do total.</summary>
    public DateOnly? InicioDaObra(int contrato) => _inicioDaObra.GetValueOrDefault(contrato);

    public decimal MedidoNoMes(DateOnly mes) => _medicoesDoMes[mes].Where(m => !m.Reajuste).Sum(m => m.Valor);

    public decimal MediaDosSeisMeses(DateOnly mes)
    {
        var anteriores = Enumerable.Range(1, 6).Select(i => mes.AddMonths(-i)).Where(m => m >= Inicio).ToList();
        return anteriores.Count == 0 ? 0 : anteriores.Sum(MedidoNoMes) / anteriores.Count;
    }

    /// <summary>Mês fechado com menos de 40% da média dos 6 anteriores: "medições ainda não lançadas".</summary>
    public bool PoucaMedicao(DateOnly mes)
    {
        var media = MediaDosSeisMeses(mes);
        return media > 0 && MedidoNoMes(mes) < 0.4m * media;
    }

    /// <summary>Retido da medição: o informado ou a regra da obra; sem os dois, a média do contrato.</summary>
    public decimal Retido(MedicaoNoResultado m) => m.Retido ?? (m.Valor * _taxaRetida.GetValueOrDefault(m.Contrato));

    public decimal Receita(TipoDeAnalise tipo, int contrato, Func<DateOnly, bool> noPeriodo)
    {
        if (tipo == TipoDeAnalise.Economica)
        {
            return Medido(contrato, noPeriodo);
        }

        var centros = CentrosDe(contrato);
        return Dados.Recebidos.Where(r => centros.Contains(r.Sk) && noPeriodo(r.Mes)).Sum(r => r.Valor);
    }

    public BaseObra Base(TipoDeAnalise tipo, int contrato, Func<DateOnly, bool> noPeriodo)
    {
        if (tipo == TipoDeAnalise.Economica)
        {
            return RegrasDoResultado.BaseEconomica(Medicoes(contrato, noPeriodo));
        }

        var centros = CentrosDe(contrato);
        bool NoEscopo(int sk, DateOnly mes) => centros.Contains(sk) && noPeriodo(mes);
        return RegrasDoResultado.BaseFinanceira(
            Dados.Recebidos.Where(r => NoEscopo(r.Sk, r.Mes)),
            [.. Dados.Eventos.Where(e => NoEscopo(e.Sk, e.Mes))],
            Dados.LiquidosRecebidos?.Where(a => NoEscopo(a.Sk, a.Mes)).ToList(),
            Dados.Conciliacao?.Where(c => NoEscopo(c.Sk, c.Mes)).ToList());
    }

    public static string CategoriaNaEconomica(LancamentoEconomico r) =>
        r.Grupo == "NAO_OBRA" ? ForaDaObra(r.Categoria)
        : r.Retirada ? CategoriaDeGasto.Retirada
        : r.DoGrupo && r.Categoria == CategoriaDeGasto.Equipamentos ? CategoriaDeGasto.Proprio
        : r.Categoria;

    public static string CategoriaNaFinanceira(LancamentoPago r) =>
        r.Retirada ? CategoriaDeGasto.Retirada : r.Grupo == "NAO_OBRA" ? ForaDaObra(r.Categoria) : r.Categoria;

    /// <summary><c>custos</c>: tudo o que foi gasto nos centros, no período.</summary>
    public Custos Gastos(TipoDeAnalise tipo, IEnumerable<int> centros, Func<DateOnly, bool> noPeriodo)
    {
        var custos = new Custos();
        foreach (var sk in centros)
        {
            if (tipo == TipoDeAnalise.Economica)
            {
                foreach (var r in _economico[sk].Where(r => noPeriodo(r.Mes)))
                {
                    var categoria = CategoriaNaEconomica(r);
                    var impostoDaNota = r.ImpostoDaNota && categoria == CategoriaDeGasto.Impostos;
                    var nome = impostoDaNota ? "Pós-faturamento lançado nas notas (PIS, COFINS, CSLL, IRPJ)"
                        : r.TipoDeGasto.Length > 0 ? r.TipoDeGasto : "(sem tipo)";
                    custos.Somar(categoria, nome, r.Valor);
                    if (impostoDaNota)
                    {
                        custos.SomarImpostoLancado(r.Valor);
                    }
                }
            }
            else
            {
                foreach (var r in _pagos[sk].Where(r => noPeriodo(r.Mes)))
                {
                    custos.Somar(CategoriaNaFinanceira(r), r.Subtipo.Length > 0 ? r.Subtipo : "(sem tipo)", r.Valor);
                }
            }
        }

        custos.Fechar();
        return custos;
    }

    /// <summary>
    /// <c>custoObra</c>: custo dos centros do contrato; na Econômica soma o retido na nota e a provisão do
    /// pós-faturamento.
    /// </summary>
    public Custos CustoDaObra(TipoDeAnalise tipo, int contrato, Func<DateOnly, bool> noPeriodo)
    {
        var custos = Gastos(tipo, CentrosDe(contrato), noPeriodo);
        if (tipo == TipoDeAnalise.Financeira)
        {
            return custos;
        }

        var provisao = Provisao(contrato);
        var medicoes = Medicoes(contrato, noPeriodo).ToList();
        custos.AcrescentarImpostos(
            Meses.Where(noPeriodo).Sum(m => provisao.GetValueOrDefault(m)),
            medicoes.Sum(Retido),
            medicoes.Where(m => m.RetidoPelaRegra).Sum(Retido),
            $"Pós-faturamento estimado ({TextoDoPosFaturamento}, nota sem esses impostos lançados)");
        return custos;
    }

    /// <summary>Escritório e Matriz sem guias de imposto (já estão nas obras) e sem retirada de sócios.</summary>
    public TaxaDoEscritorio Escritorio(TipoDeAnalise tipo, Func<DateOnly, bool> noPeriodo)
    {
        if (!VeEscritorio)
        {
            return new(0, 0, 0);
        }

        var gastos = Gastos(tipo, TodosOsCentros.Where(sk => Tipo(sk) == TipoDeCentro.Administracao), noPeriodo);
        var receita = Contratos.Sum(k => Receita(tipo, k.Id, noPeriodo));
        var escritorio = gastos.Total - gastos.Proprio - gastos.Impostos;
        return new(escritorio, receita != 0 ? escritorio / receita : 0, receita);
    }

    private static string ForaDaObra(string categoria) =>
        categoria == CategoriaDeGasto.Financeiro ? CategoriaDeGasto.Financeiro
        : categoria == CategoriaDeGasto.Investimento ? CategoriaDeGasto.Investimento
        : CategoriaDeGasto.Adiantamento;

    // Em cada mês, quanto do estimado (medido × 5,53%, acumulado) ainda não foi lançado nas notas; o mês recebe a variação.
    private Dictionary<DateOnly, decimal> Provisao(int contrato)
    {
        if (_provisoes.TryGetValue(contrato, out var pronta))
        {
            return pronta;
        }

        var aliquota = _contratos.GetValueOrDefault(contrato)?.FaturaPropria == true ? PosFaturamento : 0;
        var centros = CentrosDe(contrato);
        var provisao = new Dictionary<DateOnly, decimal>();
        decimal estimado = 0, lancado = 0, anterior = 0;
        foreach (var mes in Meses)
        {
            estimado += Medido(contrato, m => m == mes) * aliquota;
            lancado += Gastos(TipoDeAnalise.Economica, centros, m => m == mes).ImpostoLancado;
            var acumulada = Math.Max(0, estimado - lancado);
            provisao[mes] = acumulada - anterior;
            anterior = acumulada;
        }

        return _provisoes[contrato] = provisao;
    }

    private void CalcularRetencoes(IReadOnlyList<MedicaoNoResultado> medicoes)
    {
        var informadas = medicoes.Where(m => m.Retido is not null && m.Valor > 0).ToList();
        var total = informadas.Sum(m => m.Valor);
        var geral = informadas.Sum(m => m.Retido!.Value) / (total != 0 ? total : 1);
        foreach (var k in Contratos)
        {
            var doContrato = informadas.Where(m => m.Contrato == k.Id).ToList();
            var valor = doContrato.Sum(m => m.Valor);
            _taxaRetida[k.Id] = valor != 0 ? doContrato.Sum(m => m.Retido!.Value) / valor : geral;
        }
    }

    private void MarcarInicioEFim(int contrato)
    {
        var meses = _medicoes[contrato].Select(m => m.Mes).Order().ToList();
        _ultimaMedicao[contrato] = meses.Count > 0 ? meses[^1] : null;
        var custoDoMes = CentrosDe(contrato).SelectMany(sk => _economico[sk])
            .Where(r => CategoriaNaEconomica(r) != CategoriaDeGasto.Adiantamento)
            .GroupBy(r => r.Mes)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Valor));
        var total = custoDoMes.Values.Sum();
        var acumulado = 0m;
        DateOnly? doCusto = null;
        foreach (var mes in custoDoMes.Keys.Order())
        {
            acumulado += custoDoMes[mes];
            if (acumulado > total * 0.01m)
            {
                doCusto = mes;
                break;
            }
        }

        _inicioDaObra[contrato] = new[] { meses.Count > 0 ? meses[0] : (DateOnly?)null, doCusto }.Min();
    }
}
