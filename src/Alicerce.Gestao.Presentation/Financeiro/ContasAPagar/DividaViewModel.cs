using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Empréstimos e financiamentos: resumo e contratos.</summary>
public sealed partial class DividaViewModel(Action<Ficha> abrirFicha) : ObservableObject
{
    private static readonly (string? Chave, string Nome)[] NomesDosTipos =
    [
        (null, "Tudo"), (GruposDeTitulo.Emprestimos, "Empréstimos"), (GruposDeTitulo.Financiamentos, "Financiamentos"),
        (EstadoDaDivida.SoLimite, "Limite bancário"),
    ];

    private ModeloDasContasAPagar? _modelo;
    private IReadOnlyList<MesDeParcelas> _meses = [];
    private DateOnly? _mes;
    private bool _montando;

    public EstadoDaDivida Estado { get; private set; } = new();

    public IReadOnlyList<Legenda> LegendasDasParcelas { get; } =
    [
        new("Empréstimos pagos", CoresDasContasAPagar.Emprestimo), new("Financiamentos pagos", CoresDasContasAPagar.Financiamento),
        new("Empréstimos a pagar", CoresDasContasAPagar.EmprestimoAPagar),
        new("Financiamentos a pagar", CoresDasContasAPagar.FinanciamentoAPagar),
    ];

    public IReadOnlyList<Legenda> LegendasDosCredores { get; } =
    [
        new("Empréstimo", CoresDasContasAPagar.Emprestimo), new("Financiamento", CoresDasContasAPagar.Financiamento),
        new("Limite usado", CoresDasContasAPagar.Limite),
    ];

    public IReadOnlyList<Legenda> LegendasDosJuros { get; } =
        [new("giro", CoresDasContasAPagar.Emprestimo), new("equipamento", CoresDasContasAPagar.Financiamento)];

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string DetalheDaManchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> EscolhasDeTipo { get; set; } = [];

    [ObservableProperty]
    public partial string CredorEscolhido { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool TemCredor { get; set; }

    [ObservableProperty]
    public partial IndicadorViewModel? Total { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Segmento> BarraDoTotal { get; set; } = [];

    [ObservableProperty]
    public partial IndicadorViewModel? Limite { get; set; }

    [ObservableProperty]
    public partial double FracaoDoLimite { get; set; }

    [ObservableProperty]
    public partial bool LimiteNoFim { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorViewModel> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDasParcelas { get; set; } = string.Empty;

    [ObservableProperty]
    public partial GraficoDeColunas Grafico { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeMes { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Mes { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMes))]
    public partial Detalhe? DetalheDoMes { get; set; }

    public bool TemMes => DetalheDoMes is not null;

    [ObservableProperty]
    public partial string Alivios { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeBarra> Credores { get; set; } = [];

    [ObservableProperty]
    public partial string ResumoDosJuros { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeBarra> Juros { get; set; } = [];

    [ObservableProperty]
    public partial string NotaDosJuros { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TituloDosContratos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int Quantidade { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContrato> Contratos { get; set; } = [];

    public IReadOnlyList<Opcao> Colunas { get; } =
    [
        new("saldo", "Parcelas a pagar"), new("sd", "Saldo devedor est."), new("parcela", "Parcela"), new("taxa", "Taxa a.m."),
        new("pagas", "Pagas"), new("cred", "Credor"), new("h", "Contrato"), new("tipo", "Tipo"), new("prox", "Próxima parcela"),
    ];

    [ObservableProperty]
    public partial Opcao? Coluna { get; set; }

    [ObservableProperty]
    public partial string RotuloDoSentido { get; set; } = string.Empty;

    public void Receber(ModeloDasContasAPagar modelo)
    {
        _modelo = modelo;
        Montar();
    }

    public void Mudar(Func<EstadoDaDivida, EstadoDaDivida> mudanca)
    {
        Estado = mudanca(Estado);
        Montar();
    }

    partial void OnColunaChanged(Opcao? value)
    {
        if (!_montando && value?.Chave is { } coluna && coluna != Estado.Ordem.Coluna)
        {
            var numerica = coluna is "saldo" or "sd" or "parcela" or "taxa" or "pagas";
            Mudar(e => e with { Ordem = new(coluna, numerica ? -1 : 1) });
        }
    }

    partial void OnMesChanged(Opcao? value)
    {
        if (_montando || value is null)
        {
            return;
        }

        _mes = value.Chave is { } chave
            ? _meses[int.Parse(chave, System.Globalization.CultureInfo.InvariantCulture)].Mes
            : null;
        Montar();
    }

    [RelayCommand]
    private void SelecionarMes(int indice)
    {
        var mes = _meses[indice].Mes;
        _mes = _mes == mes ? null : mes;
        Montar();
    }

    [RelayCommand]
    private void TodosOsCredores() => Mudar(e => e with { Credor = null });

    [RelayCommand]
    private void InverterOrdem() => Mudar(e => e with { Ordem = e.Ordem with { Sentido = -e.Ordem.Sentido } });

    private void AlternarCredor(string credor) => Mudar(e => e with { Credor = e.Credor == credor ? null : credor });

    private void Montar()
    {
        if (_modelo is null)
        {
            return;
        }

        var analise = new AnaliseDaDivida(_modelo, Estado);
        var textos = new TextosDaDivida(_modelo, analise);
        _montando = true;
        Manchete = textos.Manchete;
        DetalheDaManchete = textos.DetalheDaManchete;
        EscolhasDeTipo =
        [
            .. NomesDosTipos.Select(t => new Escolha(t.Nome, Estado.Tipo == t.Chave,
                new RelayCommand(() => Mudar(e => e with { Tipo = t.Chave, Credor = null })))),
        ];
        TemCredor = Estado.Credor is not null;
        CredorEscolhido = "× só " + Estado.Credor;
        Total = Manter(Total, textos.DividaTotal());
        BarraDoTotal =
        [
            new(analise.CapitalDeGiro, CoresDasContasAPagar.Emprestimo), new(analise.Equipamentos, CoresDasContasAPagar.Financiamento),
            new(analise.LimiteUsado, CoresDasContasAPagar.Limite),
        ];
        Limite = Manter(Limite, textos.LimiteBancario());
        FracaoDoLimite = analise.LimiteTotal == 0 ? 0 : (double)(analise.LimiteUsado / analise.LimiteTotal);
        LimiteNoFim = FracaoDoLimite > 0.9;
        var abertos = Indicadores.Select(i => i.Aberto).ToList();
        var indicadores = textos.DemaisIndicadores();
        for (var i = 0; i < Math.Min(abertos.Count, indicadores.Count); i++)
        {
            indicadores[i].Aberto = abertos[i];
        }

        Indicadores = indicadores;
        MontarParcelas(analise, textos);
        MontarCredores(analise);
        MontarJuros(analise, textos);
        MontarContratos(analise, textos);
        _montando = false;
    }

    private static IndicadorViewModel Manter(IndicadorViewModel? anterior, IndicadorViewModel novo)
    {
        novo.Aberto = anterior?.Aberto == true && novo.TemDetalhe;
        return novo;
    }

    private void MontarParcelas(AnaliseDaDivida analise, TextosDaDivida textos)
    {
        _meses = analise.Meses();
        var corrente = new DateOnly(_modelo!.Hoje.Year, _modelo.Hoje.Month, 1);
        var selecionado = _mes is { } m ? _meses.ToList().FindIndex(x => x.Mes == m) : -1;
        TituloDasParcelas = textos.TituloDasParcelas(_meses);
        Grafico = new(
            [.. _meses.Select(x => new Coluna(
                Texto.Mes(x.Mes),
                [
                    new(x.EmprestimosPagos, CoresDasContasAPagar.Emprestimo),
                    new(x.FinanciamentosPagos, CoresDasContasAPagar.Financiamento),
                    new(x.EmprestimosAPagar, CoresDasContasAPagar.EmprestimoAPagar),
                    new(x.FinanciamentosAPagar, CoresDasContasAPagar.FinanciamentoAPagar),
                ],
                Nota: x.Mes == corrente ? "hoje" : null))],
            "Parcelas de dívida por mês: " + string.Join("; ", _meses.Select(x => $"{Texto.Mes(x.Mes)} {Moeda.Compacto(x.Total)}")),
            selecionado);
        OpcoesDeMes =
        [
            new(null, "Escolher um mês"),
            .. _meses.Select((x, i) => new Opcao(
                i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                $"{Texto.Mes(x.Mes)} · {Moeda.Compacto(x.Total)}")),
        ];
        Mes = OpcoesDeMes[selecionado + 1];
        DetalheDoMes = selecionado < 0 ? null : TextosDaDivida.DetalheDoMes(_meses[selecionado]);
        Alivios = string.Join("\n", analise.Alivios(_meses).Select(TextosDaDivida.Alivio));
    }

    private void MontarCredores(AnaliseDaDivida analise)
    {
        var credores = analise.Credores();
        var maximo = credores.Count == 0 ? 1 : credores[0].Total;
        var total = credores.Sum(c => c.Total) is var soma && soma != 0 ? soma : 1;
        Credores =
        [
            .. credores.Select(c => new LinhaDeBarra(
                c.Credor, Moeda.Compacto(c.Total), Texto.Porcento(c.Total / total),
                CoresDasContasAPagar.Barra(maximo,
                    new Segmento(c.Emprestimos, CoresDasContasAPagar.Emprestimo),
                    new Segmento(c.Financiamentos, CoresDasContasAPagar.Financiamento),
                    new Segmento(c.Limite, CoresDasContasAPagar.Limite)),
                TextosDaDivida.DetalheDoCredor(c, total))
            {
                Selecionada = Estado.Credor == c.Credor,
                Abrir = new RelayCommand(() => AlternarCredor(c.Credor)),
            }),
        ];
    }

    private void MontarJuros(AnaliseDaDivida analise, TextosDaDivida textos)
    {
        var juros = analise.ComJuros();
        var maximo = juros.Count == 0 ? 1 : juros[0].Juros!.Value;
        ResumoDosJuros = textos.ResumoDosJuros;
        Juros =
        [
            .. juros.Select(c => new LinhaDeBarra(
                TextosDaDivida.NomeNosJuros(c), Moeda.Compacto(c.Juros!.Value), TextosDaDivida.TaxaCurta(c),
                CoresDasContasAPagar.Barra(maximo,
                    new Segmento(c.Juros!.Value, c.Giro ? CoresDasContasAPagar.Emprestimo : CoresDasContasAPagar.Financiamento)),
                TextosDaDivida.DetalheDosJuros(c))
            {
                Selecionada = Estado.Credor == c.Credor,
                Abrir = new RelayCommand(() => AlternarCredor(c.Credor)),
            }),
        ];
        NotaDosJuros = textos.SemJuros > 0 ? $"{textos.SemJuros} sem taxa no histórico" : string.Empty;
    }

    private void MontarContratos(AnaliseDaDivida analise, TextosDaDivida textos)
    {
        var tabela = analise.Tabela();
        List<ItemDeContrato> itens =
        [
            .. tabela.Select(c =>
            {
                var linha = TextosDaDivida.Linha(c);
                return linha with { Abrir = new RelayCommand(() => abrirFicha(Detalhar(c, linha))) };
            }),
        ];
        if (textos.LinhaDoLimite() is { } limite)
        {
            var contas = analise.Limites.Where(l => l.Limite != 0).ToList();
            itens.Add(limite with
            {
                Abrir = new RelayCommand(() => abrirFicha(new(
                    "Limites por conta", [new("Saldo lançado em", Formato.Data(contas[0].Data))], "Contas",
                    [.. contas.Select(l => new CampoDaFicha($"{l.Banco} · {l.Empresa}", $"{Moeda.Compacto(l.Usado)} de {Moeda.Compacto(l.Limite)}"))]))),
            });
        }

        Contratos = itens;
        Quantidade = tabela.Count;
        TituloDosContratos = textos.TituloDosContratos;
        Coluna = Colunas.First(c => c.Chave == Estado.Ordem.Coluna);
        RotuloDoSentido = Estado.Ordem.Sentido > 0 ? "▲ crescente" : "▼ decrescente";
    }

    private static Ficha Detalhar(ContratoDeDivida contrato, ItemDeContrato linha) => new(
        contrato.Credor,
        [
            new("Fornecedor", contrato.Fornecedor),
            new("Contrato", contrato.Historico),
            new("Tipo", linha.Tipo + " · " + TextosDaDivida.OrigemDoTipo(contrato)),
            new("Parcela", linha.Parcela),
            new("Pagas", linha.Pagas),
            new("Taxa a.m. (est.)", linha.Taxa),
            new("Saldo devedor (est.)", linha.SaldoDevedor),
            new("Parcelas a pagar", linha.APagar),
            new("Próxima → fim", linha.Proxima),
        ],
        string.Empty, []);
}
