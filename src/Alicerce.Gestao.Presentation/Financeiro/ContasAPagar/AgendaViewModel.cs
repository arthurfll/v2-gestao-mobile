using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Agenda de pagamentos: resumo e lista dos títulos.</summary>
public sealed partial class AgendaViewModel : ObservableObject
{
    private const int PartesNaTela = 8;

    private static readonly (string Chave, string Nome)[] NomesDosPeriodos =
    [
        (Periodos.Vencidos, "Vencidos"), (Periodos.Hoje, "Hoje"), (Periodos.Amanha, "Amanhã"),
        (Periodos.SeteDias, "7 dias"), (Periodos.TrintaDias, "30 dias"), (Periodos.Tudo, "Tudo"),
    ];

    private static readonly (string Chave, string Nome)[] NomesDasDimensoes =
        [("p", "Prioridade"), ("g", "Grupo"), ("f", "Credor"), ("c", "Obra"), ("r", "Deve × receber")];

    private readonly Action<Ficha> _abrirFicha;
    private ModeloDasContasAPagar? _modelo;
    private IReadOnlyList<Balde> _baldes = [];
    private UnidadeDoBalde _unidade;
    private bool _montando;
    private bool _todasAsPartes;

    public AgendaViewModel(Action<Ficha> abrirFicha, Action verTitulos)
    {
        _abrirFicha = abrirFicha;
        VerTitulosCommand = new RelayCommand(verTitulos);
        Filtros = new(() => Estado, Mudar);
    }

    public EstadoDaAgenda Estado { get; private set; } = new();

    public FiltrosDaAgendaViewModel Filtros { get; }

    /// <summary>Leva à aba da lista, com a barra escolhida.</summary>
    public IRelayCommand VerTitulosCommand { get; }

    public IReadOnlyList<Legenda> LegendasDePrioridade => CoresDasContasAPagar.LegendasDePrioridade;

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string DetalheDaManchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<CartaoDaAgenda> Cartoes { get; set; } = [];

    [ObservableProperty]
    public partial bool MostrandoCaixa { get; set; }

    [ObservableProperty]
    public partial string ExplicacaoDoCaixa { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> EscolhasDePeriodo { get; set; } = [];

    [ObservableProperty]
    public partial string RotuloDoDiaUtil { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ExplicacaoDoDiaUtil { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool EscolhendoDatas { get; set; }

    [ObservableProperty]
    public partial string RotuloDasDatas { get; set; } = "Período…";

    [ObservableProperty]
    public partial DateTime? De { get; set; }

    [ObservableProperty]
    public partial DateTime? Ate { get; set; }

    [ObservableProperty]
    public partial string TituloDoGrafico { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrandoGrafico))]
    public partial bool MostrandoVencidos { get; set; }

    public bool MostrandoGrafico => !MostrandoVencidos;

    [ObservableProperty]
    public partial GraficoDeColunas Grafico { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    public partial bool SemBarras { get; set; }

    [ObservableProperty]
    public partial string AvisoDoCaixa { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool PassaDoCaixa { get; set; }

    [ObservableProperty]
    public partial string DicaDoGrafico { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeBarra { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Barra { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemBarra))]
    public partial Detalhe? DetalheDaBarra { get; set; }

    public bool TemBarra => DetalheDaBarra is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemVencidos))]
    public partial IReadOnlyList<LinhaDeCalor> Vencidos { get; set; } = [];

    public bool SemVencidos => Vencidos.Count == 0;

    [ObservableProperty]
    public partial string RodapeDosVencidos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> EscolhasDeDimensao { get; set; } = [];

    [ObservableProperty]
    public partial string ResumoDeOnde { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool PorObraAReceber { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemOnde))]
    public partial IReadOnlyList<LinhaDeBarra> Onde { get; set; } = [];

    public bool SemOnde => Onde.Count == 0;

    [ObservableProperty]
    public partial string NotaDeOnde { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool TemMaisPartes { get; set; }

    [ObservableProperty]
    public partial string RotuloDeMaisPartes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TituloDaLista { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Rodape { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int Quantidade { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<ItemDaAgenda> Itens { get; set; } = [];

    public IReadOnlyList<Opcao> Colunas { get; } =
    [
        new("d", "Vencimento"), new("f", "Credor"), new("v", "Valor"), new("c", "Obra"), new("n", "Documento"),
        new("e", "ERP"), new("h", "Histórico"),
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

    public void Mudar(Func<EstadoDaAgenda, EstadoDaAgenda> mudanca)
    {
        Estado = mudanca(Estado);
        Montar();
    }

    partial void OnColunaChanged(Opcao? value)
    {
        if (!_montando && value?.Chave is { } coluna && coluna != Estado.Ordem.Coluna)
        {
            // Como na web: o primeiro toque em valor vem do maior; em texto e data, em ordem crescente.
            Mudar(e => e with { Ordem = new(coluna, coluna == "v" ? -1 : 1) });
        }
    }

    partial void OnBarraChanged(Opcao? value)
    {
        if (_montando || value is null)
        {
            return;
        }

        var indice = value.Chave is { } chave ? int.Parse(chave, System.Globalization.CultureInfo.InvariantCulture) : -1;
        Mudar(e => e with { Dia = indice < 0 ? null : Escolhido(indice) });
    }

    partial void OnDeChanged(DateTime? value) => EscolherDatas();

    partial void OnAteChanged(DateTime? value) => EscolherDatas();

    [RelayCommand]
    private void SelecionarBarra(int indice)
    {
        var escolhida = Escolhido(indice);
        Mudar(e => e with { Dia = e.Dia == escolhida ? null : escolhida });
    }

    [RelayCommand]
    private void TirarBarra() => Mudar(e => e with { Dia = null });

    [RelayCommand]
    private void AlternarDiaUtil() => Mudar(e => e with { DiaUtil = !e.DiaUtil, Dia = null });

    [RelayCommand]
    private void AlternarDatas() => EscolhendoDatas = !EscolhendoDatas;

    [RelayCommand]
    private void InverterOrdem() => Mudar(e => e with { Ordem = e.Ordem with { Sentido = -e.Ordem.Sentido } });

    [RelayCommand]
    private void AlternarPartes()
    {
        _todasAsPartes = !_todasAsPartes;
        Montar();
    }

    private DiaSelecionado Escolhido(int indice)
    {
        var balde = _baldes[indice];
        return new(balde.De, balde.Ate, TextosDaAgenda.RotuloDoBalde(balde, _unidade));
    }

    private void EscolherDatas()
    {
        if (_montando)
        {
            return;
        }

        Mudar(e => e with
        {
            De = De is { } de ? DateOnly.FromDateTime(de) : null,
            Ate = Ate is { } ate ? DateOnly.FromDateTime(ate) : null,
            Periodo = Periodos.Livre,
            Dia = null,
        });
    }

    private void EscolherPeriodo(string periodo) => Mudar(e => e with
    {
        Periodo = periodo,
        Dia = null,
        De = null,
        Ate = null,
        // Nos vencidos, "para onde vai" vira a pergunta sobre o deve × a receber, como na web.
        Dimensao = periodo == Periodos.Vencidos ? "r" : e.Dimensao,
    });

    private void Montar()
    {
        if (_modelo is null)
        {
            return;
        }

        var analise = new AnaliseDaAgenda(_modelo, Estado);
        var textos = new TextosDaAgenda(_modelo, analise);
        _montando = true;
        Manchete = textos.Manchete;
        DetalheDaManchete = textos.DetalheDaManchete;
        Cartoes =
        [
            .. textos.Cartoes().Select(c => c with
            {
                Tocar = c.Periodo is { } periodo
                    ? new RelayCommand(() => EscolherPeriodo(periodo))
                    : new RelayCommand(() => MostrandoCaixa = !MostrandoCaixa),
            }),
        ];
        ExplicacaoDoCaixa = Cartoes[^1].Nota ?? string.Empty;
        EscolhasDePeriodo =
        [
            .. NomesDosPeriodos.Select(p => new Escolha(p.Nome, Estado.Periodo == p.Chave, new RelayCommand(() => EscolherPeriodo(p.Chave)))),
        ];
        RotuloDoDiaUtil = (Estado.DiaUtil ? "✓ " : string.Empty) + "Dia útil";
        ExplicacaoDoDiaUtil = Estado.DiaUtil
            ? "Contas de sábado e domingo estão no próximo dia útil."
            : "Contas no dia do vencimento.";
        RotuloDasDatas = Estado.Periodo == Periodos.Livre
            ? $"{(Estado.De is { } de ? Escrita.Dia(de) : "…")} – {(Estado.Ate is { } ate ? Escrita.Dia(ate) : "…")}"
            : "Período…";
        De = Estado.De?.ToDateTime(TimeOnly.MinValue);
        Ate = Estado.Ate?.ToDateTime(TimeOnly.MinValue);
        MontarGrafico(analise, textos);
        MontarOnde(analise, textos);
        MontarLista(analise, textos);
        Filtros.Sincronizar(_modelo, textos.FiltrosLigados());
        _montando = false;
    }

    private void MontarGrafico(AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        MostrandoVencidos = Estado.Periodo == Periodos.Vencidos;
        if (MostrandoVencidos)
        {
            _baldes = [];
            TituloDoGrafico = TextosDaAgenda.TituloDosVencidos;
            DicaDoGrafico = "Toque em um credor para ver os títulos. ● ainda vende = tem conta a vencer (compra recente).";
            Grafico = GraficoDeColunas.Vazio;
            DetalheDaBarra = null;
            AvisoDoCaixa = string.Empty;
            OpcoesDeBarra = [];
            SemBarras = false;
            MontarVencidos(analise, textos);
            return;
        }

        Vencidos = [];
        (_baldes, _unidade) = analise.Baldes();
        TituloDoGrafico = TextosDaAgenda.TituloDoGrafico(_unidade);
        DicaDoGrafico = "Toque em uma barra para ver só "
            + _unidade switch { UnidadeDoBalde.Dia => "aquele dia.", UnidadeDoBalde.Semana => "aquela semana.", _ => "aquele mês." };
        SemBarras = _baldes.Count == 0;
        AvisoDoCaixa = textos.AvisoDoCaixa(_baldes, _unidade);
        PassaDoCaixa = analise.PassaOCaixa(_baldes).Indice >= 0;
        var selecionada = Estado.Dia is { } dia ? _baldes.ToList().FindIndex(b => b.De == dia.De) : -1;
        var maior = _baldes.Count == 0 ? null : _baldes.MaxBy(b => b.Total);
        Grafico = new(
            [.. _baldes.Select(b => new Coluna(
                _unidade == UnidadeDoBalde.Mes ? Texto.Mes(b.De) : Escrita.Dia(b.De),
                [.. b.Partes.Select((v, i) => new Segmento(v, CoresDasContasAPagar.DaPrioridade(i)))],
                Nota: b == maior && b.Quantidade > 0 ? Moeda.Compacto(b.Total) : null))],
            $"{TituloDoGrafico}: " + string.Join("; ", _baldes.Where(b => b.Quantidade > 0)
                .Select(b => $"{TextosDaAgenda.RotuloDoBalde(b, _unidade)} {Moeda.Compacto(b.Total)}")),
            selecionada);
        OpcoesDeBarra =
        [
            new(null, "Todo o período"),
            .. _baldes.Select((b, i) => (b, i)).Where(x => x.b.Quantidade > 0).Select(x => new Opcao(
                x.i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                $"{TextosDaAgenda.RotuloDoBalde(x.b, _unidade)} · {Moeda.Compacto(x.b.Total)}")),
        ];
        var chave = selecionada < 0 ? null : selecionada.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Barra = OpcoesDeBarra.FirstOrDefault(o => o.Chave == chave) ?? OpcoesDeBarra[0];
        DetalheDaBarra = selecionada < 0 ? null : TextosDaAgenda.DetalheDoBalde(_baldes[selecionada], _unidade);
    }

    private void MontarVencidos(AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        var credores = analise.VencidosPorCredor(analise.DoPeriodo);
        var maiores = credores.Take(TextosDaAgenda.CredoresVencidosNaTela).ToList();
        var maximo = maiores.SelectMany(c => c.Faixas).DefaultIfEmpty(0).Max();
        maximo = maximo == 0 ? 1 : maximo;
        CelulaDeCalor Celula(decimal valor) => valor == 0
            ? new(string.Empty, 0, false)
            : new(Moeda.Compacto(valor), (double)(0.08m + (0.72m * valor / maximo)), valor / maximo > 0.45m);
        Vencidos =
        [
            .. maiores.Select(c => new LinhaDeCalor(
                textos.NomeNoMapa(c.Credor), Moeda.Compacto(c.Total), Celula(c.Faixas[0]), Celula(c.Faixas[1]),
                Celula(c.Faixas[2]), Celula(c.Faixas[3]), textos.DetalheDoVencido(c))
            {
                Selecionada = Estado.Filtros.Credor == c.Credor,
                Abrir = new RelayCommand(() => Alternar(f => f.Credor, c.Credor, (f, v) => f with { Credor = v })),
            }),
        ];
        RodapeDosVencidos = credores.Count == 0 ? string.Empty : TextosDaAgenda.RodapeDosVencidos(credores);
    }

    // Tocar liga o filtro; tocar de novo desliga.
    private void Alternar(Func<FiltrosDaAgenda, string?> atual, string valor, Func<FiltrosDaAgenda, string?, FiltrosDaAgenda> aplicar) =>
        Mudar(e => e with { Filtros = aplicar(e.Filtros, atual(e.Filtros) == valor ? null : valor), Dia = null });

    private void MontarOnde(AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        EscolhasDeDimensao =
        [
            .. NomesDasDimensoes.Select(d => new Escolha(d.Nome, Estado.Dimensao == d.Chave, new RelayCommand(() =>
            {
                _todasAsPartes = false;
                Mudar(e => e with { Dimensao = d.Chave });
            }))),
        ];
        ResumoDeOnde = textos.ResumoDeOnde;
        PorObraAReceber = Estado.Dimensao == "r";
        int total;
        if (PorObraAReceber)
        {
            var obras = analise.Obras();
            total = obras.Count;
            var naTela = obras.Take(_todasAsPartes ? total : PartesNaTela).ToList();
            var maximo = naTela.Select(o => Math.Max(o.Deve, o.Obra.AReceber)).DefaultIfEmpty(1).Max();
            Onde =
            [
                .. naTela.Select(o =>
                {
                    var centro = o.Obra.Centros.FirstOrDefault(c => _modelo!.Titulos.Any(t => t.Titulo.Obra == c));
                    return new LinhaDeBarra(
                        Texto.Apelido(o.Obra.Contrato), TextosDaAgenda.Cobertura(o), string.Empty,
                        CoresDasContasAPagar.Barra(maximo, new Segmento(o.Deve, CoresDasContasAPagar.Deve)),
                        TextosDaAgenda.DetalheDaObra(o))
                    {
                        Comparacao = CoresDasContasAPagar.Barra(maximo, new Segmento(o.Obra.AReceber, CoresDasContasAPagar.AReceber)),
                        Alerta = o.Cobertura < 1,
                        Selecionada = centro is not null && Estado.Filtros.Obra == centro,
                        Abrir = new RelayCommand(() =>
                        {
                            if (centro is not null)
                            {
                                Alternar(f => f.Obra, centro, (f, v) => f with { Obra = v });
                            }
                        }),
                    };
                }),
            ];
            NotaDeOnde = "Barra de cima: deve. De baixo: a receber. O número é quantas vezes o a receber cobre o que deve.";
        }
        else
        {
            var partes = analise.ParaOndeVai(Estado.Dimensao);
            total = partes.Count;
            var naTela = Math.Min(total, _todasAsPartes ? total : PartesNaTela);
            var maximo = total == 0 ? 1 : partes[0].Total;
            Onde =
            [
                .. partes.Take(naTela).Select((p, i) => new LinhaDeBarra(
                    textos.NomeDaParte(p), Moeda.Compacto(p.Total), textos.ParticipacaoDaParte(partes, i),
                    CoresDasContasAPagar.Barra(maximo, p.Partes.Select((v, j) => new Segmento(v, CoresDasContasAPagar.DaPrioridade(j)))),
                    textos.DetalheDaParte(partes, i))
                {
                    Selecionada = FiltroDaDimensao(Estado.Filtros) == p.Chave,
                    Abrir = new RelayCommand(() => FiltrarPelaParte(p.Chave)),
                }),
            ];
            NotaDeOnde = total == 0 ? string.Empty : textos.NotaDeOnde(partes, naTela);
        }

        TemMaisPartes = total > PartesNaTela;
        RotuloDeMaisPartes = _todasAsPartes ? "Ver só os maiores" : $"Ver todos ({total})";
    }

    private string? FiltroDaDimensao(FiltrosDaAgenda f) => Estado.Dimensao switch
    {
        "p" => f.Prioridade,
        "f" => f.Credor,
        "c" => f.Obra,
        _ => f.Grupo,
    };

    private void FiltrarPelaParte(string chave) => Alternar(FiltroDaDimensao, chave, (f, v) => Estado.Dimensao switch
    {
        "p" => f with { Prioridade = v },
        "f" => f with { Credor = v },
        "c" => f with { Obra = v },
        _ => f with { Grupo = v, Subgrupo = null },
    });

    private void MontarLista(AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        var tabela = analise.Tabela();
        var porData = Estado.Ordem.Coluna == "d";
        var totais = tabela.GroupBy(r => analise.Dia(r.Resumo.Vencimento))
            .ToDictionary(g => g.Key, g => Agrupamento.SomaEmCentavos(g.Select(r => r.Resumo.Valor)) / 100);
        var itens = new List<ItemDaAgenda>(tabela.Count + totais.Count);
        DateOnly? dia = null;
        foreach (var linha in tabela)
        {
            var r = linha.Resumo;
            var doDia = analise.Dia(r.Vencimento);
            if (porData && doDia != dia)
            {
                dia = doDia;
                itens.Add(new(true, textos.CabecalhoDoDia(doDia), Texto.Reais(totais[doDia])));
            }

            var vencimento = textos.Vencimento(r);
            itens.Add(new(false, vencimento, Texto.Reais(r.Valor))
            {
                Vencido = r.Vencimento < _modelo!.Hoje,
                Credor = r.Fornecedor,
                Origem = string.Join(" · ", new[] { Texto.Apelido(r.Obra), r.Numero, Erps.Nome(r.Erp) }.Where(t => t.Length > 0)),
                Historico = r.Historico,
                Parcial = TextosDaAgenda.RotuloParcial(linha),
                Abrir = new RelayCommand(() => _abrirFicha(Detalhar(linha, vencimento))),
            });
        }

        Itens = itens;
        Quantidade = tabela.Count;
        TituloDaLista = textos.TituloDaLista;
        Rodape = TextosDaAgenda.Rodape(tabela);
        Coluna = Colunas.First(c => c.Chave == Estado.Ordem.Coluna);
        RotuloDoSentido = Estado.Ordem.Sentido > 0 ? "▲ crescente" : "▼ decrescente";
    }

    private Ficha Detalhar(ResumoDaAgenda<TituloClassificado> linha, string vencimento)
    {
        var r = linha.Resumo;
        List<CampoDaFicha> campos = [new("Vencimento", $"{Formato.Data(r.Vencimento)} ({vencimento})"), new("Valor", Texto.Reais(r.Valor))];
        void Campo(string rotulo, string texto)
        {
            if (texto.Length > 0)
            {
                campos.Add(new(rotulo, texto));
            }
        }

        Campo("Parcial", TextosDaAgenda.RotuloParcial(linha));
        Campo("CNPJ/CPF", r.Documento);
        Campo("Obra", r.Obra);
        Campo("Grupo", string.Join(" · ", linha.Linhas.Select(l => GruposDeTitulo.Nome(l.Titulo.Grupo)).Distinct(StringComparer.Ordinal)));
        Campo("Subgrupo", r.Subgrupo);
        Campo("Prioridade", string.Join(" · ", linha.Linhas.Select(l => Prioridades.Nome(l.Prioridade)).Distinct(StringComparer.Ordinal)));
        Campo("Documento", r.Numero);
        Campo("ERP", Erps.Nome(r.Erp));
        Campo("Empresa", r.Empresa);
        Campo("Nomes no ERP", string.Join(" / ", _modelo!.NomesNoErp(linha.Linhas[0].Credor)));
        Campo("Histórico", r.Historico);
        return new(
            r.Fornecedor, campos, linha.Linhas.Count > 1 ? $"Linhas no ERP ({linha.Linhas.Count})" : string.Empty,
            linha.Linhas.Count > 1
                ?
                [
                    .. linha.Linhas.Select(l => new CampoDaFicha(
                        $"{Texto.Reais(l.Titulo.Valor)} · {l.Titulo.Obra}",
                        $"{GruposDeTitulo.Nome(l.Titulo.Grupo)} · {l.Titulo.Subgrupo}\n{l.Titulo.Historico}")),
                ]
                : []);
    }
}
