using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;

/// <summary>Financeiro › Folha e estrutura (docs/telas/folha.md).</summary>
public sealed partial class FolhaViewModel(ILeitorDaFolha leitor) : TelaViewModel
{
    private static readonly string[] CoresDasSeries = ["Serie1", "Serie2", "Serie3", "Serie4", "Serie5", "Serie6"];

    private ModeloDaFolha? _modelo;
    private AnaliseDaFolha? _analise;
    private FiltroDaFolha _filtro = new();
    private bool _montando;
    private DateOnly? _mes;
    private DateOnly? _mesDaEstrutura;

    public GavetaDaFolhaViewModel Gaveta { get; } = new();

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Periodos { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Periodo { get; set; }

    public IReadOnlyList<Opcao> Tipos { get; } =
        [new(null, "Toda a folha"), .. Serie.Todas.Select(s => new Opcao(s.Chave, s.Nome))];

    [ObservableProperty]
    public partial Opcao? Tipo { get; set; }

    public IReadOnlyList<Opcao> Locais { get; } =
        [new(null, "Todos os locais"), .. Categorias.Locais.Select(l => new Opcao(l, Categorias.NomeDoLocal(l)))];

    [ObservableProperty]
    public partial Opcao? Local { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeObra { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Obra { get; set; }

    [ObservableProperty]
    public partial bool ObraFiltrada { get; set; }

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial Detalhe? Base { get; set; }

    [ObservableProperty]
    public partial bool MostrandoBase { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorViewModel> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoGrafico { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Legenda> Legendas { get; set; } = [];

    [ObservableProperty]
    public partial GraficoDeColunas Grafico { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    public partial GraficoDeRazao Razao { get; set; } = GraficoDeRazao.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMes))]
    public partial Detalhe? DetalheDoMes { get; set; }

    [ObservableProperty]
    public partial string ResumoDasObras { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemObras))]
    public partial IReadOnlyList<LinhaDeObra> Obras { get; set; } = [];

    public IReadOnlyList<Legenda> LegendasDaEstrutura { get; } =
        [new("Escritório", "Escritorio"), new("Gasto único (PLR, reforma, móveis)", "Hachura"), new("Equipamentos (manutenção)", "Serie1")];

    [ObservableProperty]
    public partial GraficoDeColunas GraficoDaEstrutura { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    public partial GraficoDeRazao RazaoDaEstrutura { get; set; } = GraficoDeRazao.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMesDaEstrutura))]
    public partial Detalhe? DetalheDaEstrutura { get; set; }

    [ObservableProperty]
    public partial string ResumoDeCem { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeCem> Cem { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Segmento> BarraDeCem { get; set; } = [];

    [ObservableProperty]
    public partial string TotalDeCem { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Estrutura { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Depositos { get; set; } = string.Empty;

    public bool TemMes => DetalheDoMes is not null;

    public bool TemMesDaEstrutura => DetalheDaEstrutura is not null;

    public bool SemObras => Obras.Count == 0;

    /// <summary>Botão voltar do aparelho: fecha os lançamentos antes de sair da tela.</summary>
    public override bool Voltar()
    {
        if (!Gaveta.Aberta)
        {
            return false;
        }

        Gaveta.Aberta = false;
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _modelo = new ModeloDaFolha(resposta.Valor);
        var ano = _modelo.Dados.Hoje.Year;
        _montando = true;
        Periodos =
        [
            new(null, "Últimos 12 meses"),
            .. _modelo.Anos.Select(a => new Opcao(
                a.ToString(System.Globalization.CultureInfo.InvariantCulture),
                a == ano ? $"{a} (até {Texto.Mes(_modelo.Fechados[^1])})" : $"{a}")),
        ];
        Periodo = Periodos.FirstOrDefault(p => p.Chave == _filtro.Ano?.ToString(System.Globalization.CultureInfo.InvariantCulture)) ?? Periodos[0];
        Tipo = Tipos.First(t => t.Chave == _filtro.Tipo);
        Local = Locais.First(l => l.Chave == _filtro.Local);
        _montando = false;
        var fora = _modelo.Dados.CentrosExcluidos;
        Base = new("caixa realizado · base = medido", [],
            "Pagamentos realizados (caixa), consolidado Alicerce + V2, sem lançamentos internos do grupo. Base dos "
            + "percentuais: medido das medições do site (parte da Alicerce)."
            + (fora.Count == 0 ? string.Empty
                : "\n\nCentros fora dos números (filtro do Administrador):\n· " + string.Join("\n· ", fora)));
        Montar();
        TemDados = true;
    }

    partial void OnPeriodoChanged(Opcao? value) => Filtrar(value, f => f with
    {
        Ano = value?.Chave is { } a ? int.Parse(a, System.Globalization.CultureInfo.InvariantCulture) : null,
    });

    partial void OnTipoChanged(Opcao? value) => Filtrar(value, f => f with { Tipo = value?.Chave });

    partial void OnLocalChanged(Opcao? value) => Filtrar(value, f => f with { Local = value?.Chave });

    partial void OnObraChanged(Opcao? value) => Filtrar(value, f => f with { Obra = value?.Chave });

    // A lista de escolha anula a seleção enquanto troca as opções: isso não é um filtro.
    private void Filtrar(Opcao? escolhida, Func<FiltroDaFolha, FiltroDaFolha> mudar)
    {
        if (_montando || escolhida is null)
        {
            return;
        }

        _filtro = mudar(_filtro);
        Montar();
    }

    [RelayCommand]
    private void TodasAsObras()
    {
        _filtro = _filtro with { Obra = null };
        Montar();
    }

    [RelayCommand]
    private void AlternarBase() => MostrandoBase = !MostrandoBase;

    [RelayCommand]
    private void SelecionarMes(int indice)
    {
        var mes = _analise!.Visiveis[indice];
        _mes = _mes == mes ? null : mes;
        MontarGrafico();
    }

    [RelayCommand]
    private void SelecionarMesDaEstrutura(int indice)
    {
        var mes = _analise!.Visiveis[indice];
        _mesDaEstrutura = _mesDaEstrutura == mes ? null : mes;
        MontarEstrutura();
    }

    [RelayCommand]
    private void VerLancamentos()
    {
        if (_mes is { } mes)
        {
            Gaveta.Abrir(_analise!.AbrirFolha(mes));
        }
    }

    [RelayCommand]
    private void VerLancamentosDaEstrutura()
    {
        if (_mesDaEstrutura is { } mes)
        {
            Gaveta.Abrir(_analise!.AbrirEstrutura(mes));
        }
    }

    private void Montar()
    {
        if (_modelo is null)
        {
            return;
        }

        _analise = new AnaliseDaFolha(_modelo, _filtro);
        _filtro = _analise.Filtro;
        _montando = true;
        OpcoesDeObra = [new(null, "Todas as obras"), .. _analise.Obras.Select(o => new Opcao(o, o))];
        Obra = OpcoesDeObra.First(o => o.Chave == _filtro.Obra);
        _montando = false;
        ObraFiltrada = _filtro.Obra is not null;

        var textos = new TextosDaFolha(_modelo, _analise);
        Manchete = textos.Manchete;
        var abertos = Indicadores.Select(i => i.Aberto).ToList();
        var indicadores = textos.Indicadores();
        for (var i = 0; i < Math.Min(abertos.Count, indicadores.Count); i++)
        {
            indicadores[i].Aberto = abertos[i];
        }

        Indicadores = indicadores;
        TituloDoGrafico = $"{textos.NomeDoTipo} · pago por mês"
            + (_filtro.Local is null ? string.Empty : " · " + Categorias.NomeDoLocal(_filtro.Local).ToLowerInvariant())
            + (_filtro.Obra is null ? string.Empty : " · " + _filtro.Obra);
        Legendas = [.. _analise.Series.Select(s => new Legenda(s.Nome, Cor(s))), new("mesmo mês do ano anterior (tracejado)", "Ink2")];
        MontarGrafico();
        MontarObras(textos);
        MontarEstrutura();
        MontarCem(textos);
    }

    private static string Cor(Serie serie) => CoresDasSeries[Serie.Todas.ToList().FindIndex(s => s.Chave == serie.Chave)];

    private void MontarGrafico()
    {
        var analise = _analise!;
        var meses = analise.GraficoPrincipal();
        var selecionado = _mes is { } m ? analise.Visiveis.ToList().IndexOf(m) : -1;
        Grafico = new(
            [.. meses.Select(mes => new Coluna(
                Texto.Mes(mes.Mes) + (mes.Parcial ? "*" : string.Empty),
                [.. mes.Camadas.Select((v, i) => new Segmento(v, Cor(analise.Series[i])))],
                mes.Parcial, mes.AnoAnterior,
                mes.AvisaPlr ? "PLR" : mes.AvisaSemSalario ? "sem sal." : null))],
            $"{TituloDoGrafico}: " + string.Join("; ", meses.Select(x => $"{Texto.Mes(x.Mes)} {Moeda.Compacto(x.Total)}")),
            selecionado);
        var textos = new TextosDaFolha(_modelo!, analise);
        Razao = new(
            [new([.. meses.Select(x => x.SobreMedido)], "Ink")],
            $"{textos.NomeDoTipo.ToLowerInvariant()} ÷ medido · 12 meses móveis");
        DetalheDoMes = selecionado < 0 ? null : DetalharMes(meses[selecionado]);
    }

    private Detalhe DetalharMes(MesDaFolha mes)
    {
        var analise = _analise!;
        var linhas = analise.Series.Select((s, i) => new LinhaDeDetalhe(s.Nome, Texto.Reais(mes.Camadas[i]), Cor(s))).ToList();
        if (analise.Series.Count > 1)
        {
            linhas.Add(new("Total", Texto.Reais(mes.Total)));
        }

        if (_filtro.Tipo == Categorias.Rescisao && analise.Rescisoes([mes.Mes]) is > 0 and var n)
        {
            linhas.Add(new("Rescisões pagas (lançamentos)", $"{n}"));
            linhas.Add(new("Rescisões ÷ salário do mês",
                _modelo!.Salario(mes.Mes) == 0 ? "—" : Texto.Porcento(analise.SobreSalario(mes.Mes))));
        }

        if (mes.AnoAnterior is { } anterior and not 0)
        {
            linhas.Add(new($"Mesmo mês de {mes.Mes.Year - 1}", Texto.Reais(anterior)));
        }

        var notas = new List<string>();
        if (_filtro.Tipo == Serie.Encargos || (_filtro.Tipo is null && (_filtro.Local is not null || _filtro.Obra is not null)))
        {
            notas.Add("Encargos lançados na Matriz acima da parte do escritório estão rateados pelas obras, pelo salário de cada uma.");
        }

        if (_modelo!.SemSalario.Contains(mes.Mes))
        {
            notas.Add("Salário de obra quase não foi lançado neste mês (pago junto com o mês seguinte) — fica fora das comparações.");
        }

        return new(
            Texto.Mes(mes.Mes) + (mes.Parcial ? " (parcial)" : string.Empty), linhas,
            notas.Count == 0 ? null : string.Join("\n\n", notas));
    }

    private void MontarObras(TextosDaFolha textos)
    {
        var analise = _analise!;
        var obras = analise.OndeEstaAFolha();
        ResumoDasObras = $"Média por mês · {textos.Periodo}"
            + (_filtro.Tipo is null ? string.Empty : $" · só {textos.NomeDoTipo.ToLowerInvariant()}")
            + (_filtro.Local is null ? string.Empty : " · " + Categorias.NomeDoLocal(_filtro.Local).ToLowerInvariant())
            + " · selo = ÷ medido da obra (destacado: acima de 1,5× a mediana das obras)";
        var maior = obras.Count == 0 ? 1 : obras[0].MediaMensal;
        var razoes = obras.Where(o => !o.Escritorio && o.SobreMedido is not null).Select(o => o.SobreMedido!.Value).Order().ToList();
        var mediana = razoes.Count == 0 ? 0 : razoes[razoes.Count / 2];
        Obras = [.. obras.Select(o =>
        {
            var linhas = new List<LinhaDeDetalhe>
            {
                new($"{textos.NomeDoTipo} por mês", Texto.Reais(o.MediaMensal)),
                new($"{textos.NomeDoTipo} no período", Texto.Reais(o.Total)),
                new("Medido no período", Texto.Reais(o.Medido)),
            };
            if (o.SobreMedido is { } r)
            {
                linhas.Add(new($"{textos.NomeDoTipo} ÷ medido", Texto.Porcento(r)));
            }

            if (o.Rescisoes > 0)
            {
                linhas.Add(new("Rescisões pagas (lançamentos)", $"{o.Rescisoes}"));
            }

            if (!o.Escritorio && o.SobreMedido is not null && mediana != 0)
            {
                linhas.Add(new("Mediana das obras", Texto.Porcento(mediana)));
            }

            var nota = o.Escritorio
                ? "Escritório Central e Matriz (os encargos da Matriz acima da parte do escritório estão nas obras)."
                : o.Pesada
                    ? $"{textos.NomeDoTipo} pesada para o que a obra mede (mais de 1,5× a mediana das obras) — conferir produtividade, rescisões e medição."
                    : null;
            return new LinhaDeObra(
                Texto.Apelido(o.Nome) + (o.Rescisoes > 0 ? $" ({o.Rescisoes})" : string.Empty),
                Moeda.Compacto(o.MediaMensal),
                maior == 0 ? 0 : (double)(o.MediaMensal / maior),
                o.Escritorio ? "—" : o.SobreMedido is { } s ? Texto.Porcento(s) : "s/ med.",
                o.Pesada, o.Escritorio, _filtro.Obra == o.Nome,
                new(o.Nome, linhas, nota),
                new RelayCommand(() =>
                {
                    _filtro = _filtro with { Obra = _filtro.Obra == o.Nome ? null : o.Nome };
                    Montar();
                }));
        })];
    }

    private void MontarEstrutura()
    {
        var analise = _analise!;
        var meses = analise.GraficoDaEstrutura();
        var selecionado = _mesDaEstrutura is { } m ? analise.Visiveis.ToList().IndexOf(m) : -1;
        GraficoDaEstrutura = new(
            [.. meses.Select(x => new Coluna(
                Texto.Mes(x.Mes) + (x.Parcial ? "*" : string.Empty),
                [new(x.Equipamentos, "Serie1"), new(x.Escritorio, "Escritorio"), new(x.GastoUnico, "Hachura", true)],
                x.Parcial))],
            "Estrutura administrativa por mês: " + string.Join("; ", meses.Select(x => $"{Texto.Mes(x.Mes)} {Moeda.Compacto(x.Total)}")),
            selecionado);
        var (minimo, maximo) = ComparacaoDaEstrutura.FaixaDoTcu;
        RazaoDaEstrutura = new(
            [new([.. meses.Select(x => x.SobreMedidoTotal)], "Ink"), new([.. meses.Select(x => x.SobreMedidoEscritorio)], "Escritorio")],
            "estrutura ÷ medido · 12 meses (escuro = total; verde = escritório)",
            new(minimo, maximo, $"faixa TCU p/ escritório ({Texto.Numero(minimo * 100, 1)}–{Texto.Numero(maximo * 100, 1)}%)"));
        if (selecionado < 0)
        {
            DetalheDaEstrutura = null;
            return;
        }

        var mes = meses[selecionado];
        var linhas = new List<LinhaDeDetalhe> { new("Escritório (recorrente)", Texto.Reais(mes.Escritorio), "Escritorio") };
        if (mes.GastoUnico != 0)
        {
            linhas.Add(new("· gasto único (PLR, reforma, móveis)", Texto.Reais(mes.GastoUnico), "Hachura"));
        }

        linhas.Add(new("· INSS do escritório (rateio)", Texto.Reais(mes.InssDoEscritorio)));
        linhas.Add(new("Equipamentos", Texto.Reais(mes.Equipamentos), "Serie1"));
        linhas.Add(new("Total", Texto.Reais(mes.Total)));
        if (mes.Medido != 0)
        {
            linhas.Add(new("Medido no mês", Texto.Reais(mes.Medido)));
        }

        DetalheDaEstrutura = new(Texto.Mes(mes.Mes) + (mes.Parcial ? " (parcial)" : string.Empty), linhas);
    }

    private void MontarCem(TextosDaFolha textos)
    {
        var partes = _analise!.DeCadaCem();
        string[] cores = ["Escritorio", "Serie1", "Hachura", "Hachura", "Fora"];
        ResumoDeCem = $"{textos.Periodo} · o que é estrutura e o que fica à parte";
        Cem = [.. partes.Select((p, i) => new ItemDeCem(
            p.Nome + (p.AParte ? " · à parte" : string.Empty), TextosDaFolha.DeCadaCem(p.SobreMedido), cores[i],
            cores[i] == "Hachura", p.AParte))];
        BarraDeCem = [.. partes.Select((p, i) => new Segmento(p.SobreMedido, cores[i], cores[i] == "Hachura"))];
        Estrutura = TextosDaFolha.DeCadaCem(partes[0].SobreMedido + partes[1].SobreMedido);
        TotalDeCem = $"com o que fica à parte: {TextosDaFolha.DeCadaCem(partes.Sum(p => p.SobreMedido))}";
        var (ano, valor) = _analise.Depositos();
        Depositos = $"+ {Moeda.Compacto(valor)} parados em depósitos recursais em {ano} (podem voltar; não são custo).";
    }
}
