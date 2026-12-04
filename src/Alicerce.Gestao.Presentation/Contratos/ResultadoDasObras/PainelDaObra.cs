using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>Todo o detalhamento de uma obra no período (<c>detalhe</c>, resultado/desenho.ts).</summary>
public sealed partial class PainelDaObra : ObservableObject
{
    // A web mostra a tabela inteira numa caixa com rolagem; aqui o resto abre por botão.
    private const int MedicoesNaTela = 12;
    private const int TiposNaCategoria = 12;
    private const int FornecedoresNaTela = 12;

    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private readonly EscolhasDoResultado _escolhas;
    private readonly ObraNoRecorte _obra;
    private readonly RecorteDoResultado _recorte;
    private readonly NomesDaAnalise _nomes;
    private readonly IReadOnlyList<ItemDeContratos> _todasAsMedicoes;
    private IReadOnlyList<Detalhe> _mesesDaCurva = [];
    private IReadOnlyList<Detalhe> _mesesDoCaixa = [];
    private GraficoDeColunas _caixa = GraficoDeColunas.Vazio;
    private GraficoDeLinhas _linhas = GraficoDeLinhas.Vazio;
    private GraficoDeColunas _colunas = GraficoDeColunas.Vazio;

    private PainelDaObra(RecorteDoResultado recorte, ObraNoRecorte obra, LinhaDaObra linha, EscolhasDoResultado escolhas)
    {
        _recorte = recorte;
        _obra = obra;
        _escolhas = escolhas;
        _nomes = NomesDaAnalise.De(recorte.Tipo);
        Ficha = MontarFicha(linha);
        Avisos = MontarAvisos(linha);
        (TituloDasCategorias, Categorias, NotaDasCategorias) = MontarCategorias();
        (SobreOsFornecedores, Fornecedores) = MontarFornecedores();
        var medicoes = obra.Medicoes();
        TituloDasMedicoes = $"Medições · {medicoes.Count} · {TextoDoResultado.Mi(medicoes.Sum(m => m.Valor))}";
        SobreAsMedicoes = Eco
            ? "Valor bruto, retenção na nota e líquido de cada medição (sem dado de recebimento)"
            : "Recebido líquido de retenção · dias para receber contados do fim do mês medido";
        MarcaDasMedicoes = Eco
            ? "* retenção não informada: média do contrato · competência anterior a jan/25"
            : "* competência anterior a jan/25";
        _todasAsMedicoes = [.. medicoes.Select(Medicao)];
        MostrarMedicoes();
        MontarCurva();
        MontarCaixa();
    }

    public IReadOnlyList<string> Ficha { get; }

    public IReadOnlyList<string> Avisos { get; }

    public bool TemAvisos => Avisos.Count > 0;

    public string TextoDosAvisos => string.Join("\n\n", Avisos);

    public string TextoDaFicha => string.Join('\n', Ficha);

    public string TituloDasCategorias { get; }

    public IReadOnlyList<ItemDeContratos> Categorias { get; }

    public string NotaDasCategorias { get; }

    public string SobreOsFornecedores { get; }

    public IReadOnlyList<ItemDeContratos> Fornecedores { get; }

    public bool SemFornecedores => Fornecedores.Count == 0;

    public string TituloDasMedicoes { get; }

    public string SobreAsMedicoes { get; }

    public string MarcaDasMedicoes { get; }

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Medicoes { get; set; } = [];

    public bool HaMaisMedicoes => _todasAsMedicoes.Count > MedicoesNaTela;

    [ObservableProperty]
    public partial string RotuloDasMedicoes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Curvas { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDaCurva { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Legenda> LegendasDaCurva { get; set; } = [];

    [ObservableProperty]
    public partial bool Acumulada { get; set; }

    public bool MesAMes => !Acumulada;

    [ObservableProperty]
    public partial GraficoDeLinhas Linhas { get; set; } = GraficoDeLinhas.Vazio;

    [ObservableProperty]
    public partial GraficoDeColunas Colunas { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMesDaCurva))]
    public partial Detalhe? DetalheDaCurva { get; set; }

    public bool TemMesDaCurva => DetalheDaCurva is not null;

    [ObservableProperty]
    public partial string TituloDoCaixa { get; set; } = string.Empty;

    public string SobreOCaixa => Eco ? "Medido − custo, acumulado mês a mês" : "Sempre em dinheiro: recebido − pago, acumulado mês a mês";

    [ObservableProperty]
    public partial GraficoDeColunas Caixa { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMesDoCaixa))]
    public partial Detalhe? DetalheDoCaixa { get; set; }

    public bool TemMesDoCaixa => DetalheDoCaixa is not null;

    private bool Eco => _recorte.Economica;

    internal static (QuadroDoResultado Quadro, PainelDaObra Painel) Montar(
        RecorteDoResultado recorte, ContratoNoResultado contrato, EscolhasDoResultado escolhas)
    {
        var obra = new ObraNoRecorte(recorte, contrato);
        var linha = obra.Linha();
        var painel = new PainelDaObra(recorte, obra, linha, escolhas);
        return (painel.Quadro(linha), painel);
    }

    private QuadroDoResultado Quadro(LinhaDaObra o)
    {
        var modelo = _recorte.Modelo;
        var k = _obra.Contrato;
        var mi = TextoDoResultado.Mi;
        var taxa = _recorte.Escritorio(_recorte.NoPeriodo).Taxa;
        var aReceber = modelo.AReceber(k.Id);
        var (aPagar, vencido) = _obra.APagar();
        var margemComoTexto = TextoDoResultado.Margem(o.Resultado, o.Custos.Total, o.Base.BaseDoPercentual, _nomes.ReceitaNoTexto, _nomes.CustoNoTexto);
        var situacaoDaMargem = o.Bloqueada ? TextoDoResultado.AConferir
            : o.Margem is not { } m ? "sem " + _nomes.ReceitaNoTexto
            : Math.Abs(m) > 1 ? margemComoTexto : $"margem {TextoDoResultado.Pct(m)}";
        var impostos = o.Custos.Impostos;

        var indicadores = new List<IndicadorViewModel>
        {
            Indicadores.Criar(
                _nomes.Receita, mi(o.Receita),
                Eco ? $"{modelo.Medicoes(k.Id, _recorte.NoPeriodo).Count()} medições no período" : "notas recebidas no período"),
            Indicadores.Criar(
                _nomes.Custo, mi(o.Custos.Total),
                o.Receita <= 0 ? string.Empty
                    : margemComoTexto.Contains('×') ? margemComoTexto
                    : $"{TextoDoResultado.Pct(o.Custos.Total / o.Receita)} do {_nomes.ReceitaNoTexto}"),
            Indicadores.Criar(
                Eco ? "Resultado da obra" : "Caixa da obra no período", mi(o.Resultado), situacaoDaMargem,
                o.Bloqueada ? Tom.Aviso : o.Resultado < 0 ? Tom.Alerta : Tom.Normal,
                o.Bloqueada ? string.Join(" · ", o.Base.Motivos) : null),
            Eco
                ? Indicadores.Criar(
                    "Depois do escritório", TextoDoResultado.Pct(o.MargemDepoisDoEscritorio, o.Bloqueada),
                    modelo.VeEscritorio ? $"escritório {mi(o.Receita * taxa)} ({TextoDoResultado.Pct(taxa)})" : "disponível para quem vê todas as obras",
                    o.Bloqueada ? Tom.Aviso : o.MargemDepoisDoEscritorio < 0 ? Tom.Alerta : Tom.Normal)

                // O dinheiro nunca depende da disponibilidade do percentual.
                : Indicadores.Criar(
                    "Últimos 3 meses", mi(o.ResultadoDosUltimos3),
                    "recebido − pago nos 3 últimos meses" + (o.MargemDosUltimos3 is null
                        ? string.Empty
                        : " · margem " + TextoDoResultado.Pct(o.MargemDosUltimos3, o.BaseDosUltimos3.Bloqueada)),
                    o.ResultadoDosUltimos3 < 0 ? Tom.Alerta : Tom.Normal),
            Eco
                ? Indicadores.Criar(
                    "Equipamento próprio", mi(o.Custos.Proprio),
                    o.Custos.Total != 0 ? $"{TextoDoResultado.Pct(o.Custos.Proprio / o.Custos.Total)} do custo" : string.Empty)
                : Indicadores.Criar("Impostos pagos pela obra", mi(impostos), "o imposto retido na nota já vem descontado do recebido"),
        };
        if (Eco)
        {
            indicadores.Add(Indicadores.Criar(
                "Saldo a medir", k.Valor != 0 ? mi(k.Valor - o.MedidoSemReajustes) : "—",
                k.Valor != 0 ? $"{TextoDoResultado.Pct(1 - (o.Executado ?? 0))} do contrato" : "contrato sem valor cadastrado"));
            indicadores.Add(Indicadores.Criar(
                "Impostos da obra", mi(impostos),
                o.Receita > 0
                    ? $"{TextoDoResultado.Pct(impostos / o.Receita)} do medido" + (o.Custos.ImpostoProvisionado > 0 ? " · parte estimada" : string.Empty)
                    : string.Empty));
        }
        else
        {
            indicadores.Add(Indicadores.Criar("A receber hoje", mi(aReceber), "medido e não recebido"));
            indicadores.Add(Indicadores.Criar(
                "A pagar hoje", mi(aPagar), vencido != 0 ? $"{mi(vencido)} vencido" : "nada vencido",
                vencido > 0 ? Tom.Aviso : Tom.Normal));
        }

        var (de, ate) = _obra.Janela;
        var periodo = _recorte.Periodo == TipoDePeriodo.Tudo ? "toda a obra" : $"{Texto.Mes(de)} a {Texto.Mes(ate)}";
        var manchete = $"{_nomes.Tipo} · {periodo}: {_nomes.ReceitaNoTexto} {mi(o.Receita)}, {_nomes.CustoNoTexto} {mi(o.Custos.Total)} → {(o.Resultado >= 0 ? "sobrou" : "faltou")} {mi(Math.Abs(o.Resultado))}"
            + (o.Receita > 0 ? $" ({(o.Bloqueada ? TextoDoResultado.AConferir : margemComoTexto)})" : string.Empty);
        return new(manchete, indicadores);
    }

    private IReadOnlyList<string> MontarFicha(LinhaDaObra o)
    {
        var k = o.Contrato;
        var mi = TextoDoResultado.Mi;
        var ficha = new List<string>
        {
            k.Situacao switch { "ATIVA" => "em execução", "FINALIZADA" => "finalizado", _ => "suspenso" },
            $"Contrato {(k.Valor != 0 ? mi(k.ValorOriginal) : "sem valor")}" + (k.Aditivos != 0 ? $" + aditivos {mi(k.Aditivos)}" : string.Empty),
            $"Medido (sem reajustes) {mi(o.MedidoSemReajustes)}"
                + (k.Valor != 0 ? $" · {TextoDoResultado.Pct(o.Executado)} do contrato · saldo a medir {mi(k.Valor - o.MedidoSemReajustes)}" : string.Empty),
        };
        if (_recorte.Modelo.InicioDaObra(k.Id) is { } inicio)
        {
            ficha.Add($"Desde {Texto.Mes(inicio)}"
                + (_recorte.Modelo.UltimaMedicao(k.Id) is { } ultima ? $" · última medição {Texto.Mes(ultima)}" : string.Empty));
        }

        if (!string.IsNullOrEmpty(k.Contratante))
        {
            ficha.Add($"Contratante {k.Contratante}");
        }

        return ficha;
    }

    private IReadOnlyList<string> MontarAvisos(LinhaDaObra o)
    {
        var avisos = new List<string>();
        if (_obra.MedidoAntesDoInicio is > 0 and var antes)
        {
            avisos.Add($"A obra começou antes de jan/25 (medido antes: {TextoDoResultado.Mi(antes)}). Os custos no banco de dados começam em jan/25; o resultado mostra só daí em diante.");
        }

        avisos.AddRange(o.Avisos.Select(a => (a.Gravidade > 0 ? "⚠ " : "ℹ ") + a.Texto));
        return avisos;
    }

    private (string Titulo, IReadOnlyList<ItemDeContratos> Itens, string Nota) MontarCategorias()
    {
        var k = _obra.Contrato;
        var custos = _recorte.Custo(k.Id, _recorte.NoPeriodo);
        var categorias = CategoriaDeGasto.De(_recorte.Tipo).ToList();
        var maior = categorias.Select(c => custos[c.Chave]).Append(1).Max();
        var itens = categorias.Where(c => custos[c.Chave] != 0).OrderByDescending(c => custos[c.Chave]).Select(c =>
        {
            var valor = custos[c.Chave];
            var estimado = c.Chave == CategoriaDeGasto.Impostos && Eco && custos.ImpostoProvisionado + custos.RetidoPelaRegra > 0;
            var cor = CoresDoResultado.Da(c.Chave);
            return new ItemDeContratos
            {
                Chave = c.Chave,
                Titulo = c.Nome + (estimado ? " (estimado)" : string.Empty),
                Valor = TextoDoResultado.Mi(valor),
                NotaDoValor = TextoDoResultado.Pct(custos.Total != 0 ? valor / custos.Total : 0),
                Barra = [new(valor, cor, c.Chave == CategoriaDeGasto.Proprio), new(maior - valor, CoresDoResultado.Nada)],
                Detalhe = new(
                    c.Nome,
                    [.. custos.Tipos(c.Chave).OrderByDescending(t => t.Value).Take(TiposNaCategoria).Select(t => new LinhaDeDetalhe(
                        t.Key, $"{TextoDoResultado.Mi(t.Value)} · {TextoDoResultado.Pct(valor != 0 ? t.Value / valor : 0)}", cor))],
                    estimado
                        ? $"Retido {Texto.Reais(custos.Retido)} + pós-faturamento lançado {Texto.Reais(custos.ImpostoLancado)} + estimado {Texto.Reais(custos.ImpostoProvisionado)}."
                        : null),
            };
        }).ToList();
        return ($"Em que se gastou · {TextoDoResultado.Mi(custos.Total)}", itens, NotaDosGastos(custos));
    }

    private string NotaDosGastos(Custos custos)
    {
        if (!Eco)
        {
            return "Pago pela data do pagamento. O imposto retido na nota já vem descontado do recebido.";
        }

        var mi = TextoDoResultado.Mi;
        var k = _obra.Contrato;
        var proprio = custos.Proprio != 0
            ? $"Equipamento próprio: {mi(custos.Proprio)} de aluguel das máquinas do grupo (ainda em pagamento). É custo da obra; o dinheiro fica no grupo. "
            : string.Empty;
        if (!k.FaturaPropria)
        {
            return proprio + $"Impostos: faturado por terceiro, que repassa o líquido: o desconto de {mi(custos.Retido)} (medido − líquido) é o imposto da obra; sem pós-faturamento.";
        }

        var estimado = _recorte.Modelo.Medido(k.Id, _recorte.NoPeriodo) * ModeloDoResultado.PosFaturamento;
        return proprio + $"Impostos: retido na nota {mi(custos.Retido)} (regra da obra em Lançamentos › Obras) + pós-faturamento: estimado {mi(estimado)} ({ModeloDoResultado.TextoDoPosFaturamento} do medido) · lançado nas notas {mi(custos.ImpostoLancado)}"
            + (custos.ImpostoProvisionado > 0 ? $" · {mi(custos.ImpostoProvisionado)} ainda sem nota." : " · vale o lançado.");
    }

    private (string Sobre, IReadOnlyList<ItemDeContratos> Itens) MontarFornecedores()
    {
        var fornecedores = _obra.Fornecedores();
        var total = fornecedores.Sum(f => f.Valor);
        var maiores = fornecedores.Take(FornecedoresNaTela).ToList();
        var sobre = $"{fornecedores.Count} fornecedores · os {FornecedoresNaTela} maiores são {TextoDoResultado.Pct(total != 0 ? maiores.Sum(f => f.Valor) / total : 0)} do custo (pela data da nota)";
        return (sobre, [.. maiores.Select((f, i) =>
        {
            var doGrupo = f.Nome.Contains("CONSTRUTORA ALICERCE", StringComparison.OrdinalIgnoreCase)
                || f.Nome.Contains("V2 ENGENHARIA", StringComparison.OrdinalIgnoreCase);
            return new ItemDeContratos
            {
                Chave = $"fornecedor{i}",
                Titulo = f.Nome.StartsWith("FOLHA DE PAGAMENTO", StringComparison.OrdinalIgnoreCase) ? "Folha própria" : f.Nome,
                Subtitulo = f.PrincipalGrupo,
                Valor = TextoDoResultado.Mi(f.Valor),
                NotaDoValor = TextoDoResultado.Pct(total != 0 ? f.Valor / total : 0),
                Barra = [new(f.Valor, CoresDoResultado.Fornecedor, doGrupo), new(maiores[0].Valor - f.Valor, CoresDoResultado.Nada)],
                Etiquetas = doGrupo ? [new("grupo", CoresDoResultado.AlertaBg, CoresDoResultado.Alerta)] : [],
                Detalhe = new(f.Nome, [new("Valor no período", Texto.Reais(f.Valor))], f.PrincipalGrupo),
            };
        })]);
    }

    private ItemDeContratos Medicao(MedicaoNoResultado m)
    {
        var antiga = m.Mes < ModeloDoResultado.Inicio;
        var retido = _recorte.Modelo.Retido(m);
        var dias = ObraNoRecorte.DiasParaReceber(m);
        var recebido = m.RecebidoLiquido != 0 ? TextoDoResultado.Mi(m.RecebidoLiquido) : "a receber";
        return new()
        {
            Chave = $"medicao{m.Id}",
            Titulo = $"{(m.Reajuste ? "Reaj." : "BM")} {m.Bm?.ToString(CultureInfo.InvariantCulture) ?? "—"} · {Texto.Mes(m.Mes)}{(antiga ? "*" : string.Empty)}",
            Subtitulo = m.Status.Length > 0 ? m.Status : "—",
            Complemento = Eco
                ? $"retenção {TextoDoResultado.Mi(retido)}{(m.Retido is null ? "*" : string.Empty)} · líquido {TextoDoResultado.Mi(m.Valor - retido)}"
                : $"recebido {recebido} · dias para receber {dias?.ToString(CultureInfo.InvariantCulture) ?? "—"}",
            Valor = TextoDoResultado.Mi(m.Valor),
        };
    }

    private void MostrarMedicoes()
    {
        Medicoes = [.. _escolhas.TodasAsMedicoes ? _todasAsMedicoes : _todasAsMedicoes.Take(MedicoesNaTela)];
        RotuloDasMedicoes = _escolhas.TodasAsMedicoes ? "Mostrar menos" : $"Ver todas as {_todasAsMedicoes.Count} medições";
    }

    [RelayCommand]
    private void AlternarMedicoes()
    {
        _escolhas.TodasAsMedicoes = !_escolhas.TodasAsMedicoes;
        MostrarMedicoes();
    }

    private void EscolherCurva(CurvaDaObra curva)
    {
        if (_escolhas.Curva != curva)
        {
            _escolhas.Curva = curva;
            _escolhas.MesDaCurva = -1;
            MontarCurva();
        }
    }

    private void MontarCurva()
    {
        Acumulada = _escolhas.Curva == CurvaDaObra.Acumulado;
        OnPropertyChanged(nameof(MesAMes));
        Curvas =
        [
            new("Acumulado", Acumulada, new RelayCommand(() => EscolherCurva(CurvaDaObra.Acumulado))),
            new("Mês a mês", !Acumulada, new RelayCommand(() => EscolherCurva(CurvaDaObra.MesAMes))),
        ];
        if (Acumulada)
        {
            MontarAcumulado();
        }
        else
        {
            MontarMensal();
        }

        MarcarCurva(_escolhas.MesDaCurva < _mesesDaCurva.Count ? _escolhas.MesDaCurva : -1);
    }

    private void MontarAcumulado()
    {
        var meses = _obra.Acumulado();
        var titulo = $"{_nomes.Receita} × {_nomes.CustoNoTexto} acumulados";
        if (meses.Count > 0)
        {
            var ultimo = meses[^1];
            var diferenca = ultimo.Receita - ultimo.Custo;
            titulo += $" · {(diferenca >= 0 ? "sobra" : "falta")} {TextoDoResultado.Mi(Math.Abs(diferenca))}"
                + (ultimo.Receita > 0
                    ? $" ({(ultimo.Bloqueado ? TextoDoResultado.AConferir : TextoDoResultado.Margem(diferenca, ultimo.Custo, ultimo.Base, _nomes.ReceitaNoTexto, _nomes.CustoNoTexto))})"
                    : string.Empty);
        }

        TituloDaCurva = titulo;
        LegendasDaCurva =
        [
            new($"{_nomes.Receita} acumulado (linha cheia)", CoresDoResultado.Medido),
            new($"{_nomes.Custo} acumulado (tracejado)", CoresDoResultado.Custo),
        ];
        _linhas = new(
            [.. meses.Select(m => Texto.Mes(m.Mes))],
            [
                new([.. meses.Select(m => m.Receita)], CoresDoResultado.Medido),
                new([.. meses.Select(m => m.Custo)], CoresDoResultado.Custo, true),
            ],
            $"{titulo}. Toque em um mês para ver os valores.");
        _mesesDaCurva = [.. meses.Select(m => new Detalhe(
            "Até " + Texto.Mes(m.Mes),
            [
                new(_nomes.Receita + " acumulado", Texto.Reais(m.Receita), CoresDoResultado.Medido),
                new(_nomes.Custo + " acumulado", Texto.Reais(m.Custo), CoresDoResultado.Custo),
                new("Resultado acumulado", Texto.Reais(m.Receita - m.Custo)),
                new("Margem acumulada", MargemDoMes(m.Receita - m.Custo, m.Base, m.Bloqueado)),
                new($"No mês: {_nomes.CustoNoTexto} por R$ 1 {_nomes.ReceitaNoTexto}", PorReal(m.CustoDoMes, m.ReceitaDoMes)),
            ]))];
    }

    private void MontarMensal()
    {
        var meses = _obra.Meses();
        var categorias = CategoriaDeGasto.De(_recorte.Tipo).ToList();
        TituloDaCurva = $"{_nomes.Receita} × {_nomes.CustoNoTexto} mês a mês";
        LegendasDaCurva =
        [
            new($"{_nomes.Receita} (linha tracejada)", "Ink2"),
            .. categorias.Select(c => new Legenda(c.Nome, c.Chave == CategoriaDeGasto.Proprio ? "Hachura" : CoresDoResultado.Da(c.Chave))),
        ];
        _colunas = new(
            [.. meses.Select(m => new Coluna(
                Texto.Mes(m.Mes),
                [.. categorias.Where(c => m.Custos[c.Chave] > 0)
                    .Select(c => new Segmento(m.Custos[c.Chave], CoresDoResultado.Da(c.Chave), c.Chave == CategoriaDeGasto.Proprio))],
                Marcador: m.Receita))],
            $"{TituloDaCurva}. Toque em um mês para ver os valores.");
        _mesesDaCurva = [.. meses.Select(m => new Detalhe(
            Texto.Mes(m.Mes),
            [
                new(_nomes.Receita, Texto.Reais(m.Receita), CoresDoResultado.Medido),
                .. categorias.Where(c => m.Custos[c.Chave] != 0)
                    .Select(c => new LinhaDeDetalhe(c.Nome, Texto.Reais(m.Custos[c.Chave]), CoresDoResultado.Da(c.Chave))),
                new("Resultado do mês", Texto.Reais(m.Receita - m.Custos.Total)),
                new("Margem do mês", MargemDoMes(m.Receita - m.Custos.Total, m.Base, m.Bloqueado)),
                new($"{_nomes.Custo} por R$ 1 {_nomes.ReceitaNoTexto}", PorReal(m.Custos.Total, m.Receita)),
            ],
            Eco ? "Medição e custo podem cair em meses diferentes; olhe o acumulado." : "O recebimento chega ~50 dias depois da medição."))];
    }

    private static string MargemDoMes(decimal resultado, decimal baseDoPercentual, bool bloqueado) =>
        TextoDoResultado.Pct(baseDoPercentual > 0 ? resultado / baseDoPercentual : null, bloqueado);

    private string PorReal(decimal custo, decimal receita) => receita > 0
        ? "R$ " + Math.Round(custo / receita, 2, MidpointRounding.AwayFromZero).ToString("#,##0.##", Cultura)
        : "sem " + _nomes.ReceitaNoTexto;

    private void MontarCaixa()
    {
        var meses = _obra.Acumulado();
        var final = meses.Count > 0 ? meses[^1].Receita - meses[^1].Custo : 0;
        TituloDoCaixa = Eco ? $"Resultado acumulado: {TextoDoResultado.Mi(final)}"
            : final >= 0 ? $"Caixa da obra: sobra {TextoDoResultado.Mi(final)}"
            : $"Empresa banca a obra: {TextoDoResultado.Mi(-final)}";
        _caixa = new(
            [.. meses.Select(m => new Coluna(
                Texto.Mes(m.Mes),
                [new(m.Receita - m.Custo, m.Receita >= m.Custo ? CoresDoResultado.Positivo : CoresDoResultado.Critico)]))],
            $"{TituloDoCaixa}. Toque em um mês para ver os valores.");
        _mesesDoCaixa = [.. meses.Select(m =>
        {
            var saldo = m.Receita - m.Custo;
            return new Detalhe(
                "Até " + Texto.Mes(m.Mes),
                [
                    new(_nomes.Receita + " acumulado", Texto.Reais(m.Receita)),
                    new(_nomes.Custo + " acumulado", Texto.Reais(m.Custo)),
                    new(Eco ? "Resultado acumulado" : saldo >= 0 ? "Sobra de caixa" : "Empresa bancando", Texto.Reais(Eco ? saldo : Math.Abs(saldo))),
                ]);
        })];
        MarcarCaixa(_escolhas.MesDoCaixa < _mesesDoCaixa.Count ? _escolhas.MesDoCaixa : -1);
    }

    [RelayCommand]
    private void SelecionarMesDaCurva(int indice) => MarcarCurva(_escolhas.MesDaCurva == indice ? -1 : indice);

    [RelayCommand]
    private void SelecionarMesDoCaixa(int indice) => MarcarCaixa(_escolhas.MesDoCaixa == indice ? -1 : indice);

    private void MarcarCurva(int indice)
    {
        _escolhas.MesDaCurva = indice;
        if (Acumulada)
        {
            Linhas = _linhas with { Selecionada = indice };
        }
        else
        {
            Colunas = _colunas with { Selecionada = indice };
        }

        DetalheDaCurva = indice >= 0 && indice < _mesesDaCurva.Count ? _mesesDaCurva[indice] : null;
    }

    private void MarcarCaixa(int indice)
    {
        _escolhas.MesDoCaixa = indice;
        Caixa = _caixa with { Selecionada = indice };
        DetalheDoCaixa = indice >= 0 && indice < _mesesDoCaixa.Count ? _mesesDoCaixa[indice] : null;
    }
}
