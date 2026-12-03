using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>A matriz de detalhamento: no celular, uma lista com o valor de uma coluna por vez.</summary>
public sealed partial class DetalhamentoViewModel(
    Func<EstadoDoFluxo> estado, Action<Func<EstadoDoFluxo, EstadoDoFluxo>> mudar,
    Action<DetalheDaLinha> abrirLinha, Action<NoDaMatriz, ColunaDaMatriz> abrirLancamentos, Action<string> abrirFicha)
    : ObservableObject
{
    private const string Total = "total";

    private AnaliseDoFluxo? _analise;
    private MatrizDoFluxo? _matriz;
    private bool _montando;
    private string _coluna = Total;

    [ObservableProperty]
    public partial string Unidade { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> EscolhasDeModo { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> EscolhasDeNivel { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeMes { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Mes { get; set; }

    [ObservableProperty]
    public partial bool TemMeses { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeColuna { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Coluna { get; set; }

    [ObservableProperty]
    public partial bool TemResultado { get; set; }

    [ObservableProperty]
    public partial string Resultado { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool ResultadoNegativo { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemAcumulado))]
    public partial string Acumulado { get; set; } = string.Empty;

    public bool TemAcumulado => Acumulado.Length > 0;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDaMatriz> Itens { get; set; } = [];

    [ObservableProperty]
    public partial string Nota { get; set; } = string.Empty;

    public void Montar(AnaliseDoFluxo analise)
    {
        _analise = analise;
        _matriz = new(analise);
        var textos = new TextosDaMatriz(analise, _matriz);
        _montando = true;
        var atual = analise.Estado;
        Unidade = textos.Unidade;
        EscolhasDeModo =
        [
            .. new[] { (ModoDaMatriz.Natureza, "Natureza"), (ModoDaMatriz.Obra, "Obra"), (ModoDaMatriz.Beneficiario, "Beneficiário") }
                .Select(m => new Escolha(m.Item2, atual.Modo == m.Item1,
                    new RelayCommand(() => mudar(e => e with { Modo = m.Item1, Nivel = 1, Abertas = new HashSet<string>() })))),
        ];
        EscolhasDeNivel =
        [
            .. Enumerable.Range(1, 4).Select(n => new Escolha($"Nível {n}", atual.Nivel == n,
                new RelayCommand(() => mudar(e => e with { Nivel = n, Abertas = new HashSet<string>() })))),
        ];

        TemMeses = _matriz.MesesDisponiveis.Count > 0;
        List<Opcao> meses = [new(null, "Todos os meses"), .. _matriz.MesesDisponiveis.Select(m => new Opcao(Chave(m), $"{Texto.Mes(m)} por semana"))];
        OpcoesDeMes = OpcoesDeMes.SequenceEqual(meses) ? OpcoesDeMes : meses;
        var mes = _matriz.Mes is { } aberto ? Chave(aberto) : null;
        Mes = OpcoesDeMes.First(o => o.Chave == mes);

        List<Opcao> colunas = [new(Total, "Total · " + _matriz.Periodo.Rotulo), .. _matriz.Colunas.Select(c => new Opcao(Chave(c.De), c.Rotulo))];
        OpcoesDeColuna = OpcoesDeColuna.SequenceEqual(colunas) ? OpcoesDeColuna : colunas;
        if (OpcoesDeColuna.All(o => o.Chave != _coluna))
        {
            _coluna = Total;
        }

        Coluna = OpcoesDeColuna.First(o => o.Chave == _coluna);
        MontarLinhas(textos);
        MontarResultado(textos);
        Nota = textos.NotaDosBeneficiarios;
        _montando = false;
    }

    partial void OnMesChanged(Opcao? value)
    {
        if (_montando || value is null)
        {
            return;
        }

        DateOnly? mes = value.Chave is { } chave
            ? DateOnly.ParseExact(chave, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
            : null;
        if (mes != estado().MesDetalhado)
        {
            mudar(e => e with { MesDetalhado = mes });
        }
    }

    partial void OnColunaChanged(Opcao? value)
    {
        if (!_montando && value?.Chave is { } chave && chave != _coluna)
        {
            _coluna = chave;
            Montar(_analise!);
        }
    }

    private static string Chave(DateOnly data) => data.ToString("yyyy'-'MM'-'dd", System.Globalization.CultureInfo.InvariantCulture);

    private ColunaDaMatriz Escolhida() =>
        _coluna == Total ? _matriz!.ColunaTotal : _matriz!.Colunas.First(c => Chave(c.De) == _coluna);

    private void MontarLinhas(TextosDaMatriz textos)
    {
        var coluna = Escolhida();
        Itens =
        [
            .. _matriz!.Linhas().Select(linha =>
            {
                var no = linha.No;
                if (linha.Escondidos > 0)
                {
                    return new ItemDaMatriz(TextosDaMatriz.MaisBeneficiarios(linha.Escondidos), string.Empty, string.Empty, no.Nivel + 1)
                    {
                        EhMais = true,
                        Abrir = new RelayCommand(() => mudar(e => e with { Abertas = new HashSet<string>(e.Abertas) { no.Id + "+" } })),
                    };
                }

                var valor = no.Valor(coluna);
                return new ItemDaMatriz(no.Rotulo, textos.Valor(valor), Comparacao(textos, no, coluna), no.Nivel)
                {
                    Forte = no.Nivel == 1,
                    Calculada = no.Calculada,
                    Negativa = valor < 0 && (no.Calculada || no.Tipo == TipoDeNo.Resultado),
                    Ruim = coluna.Tipo == TipoDeColuna.Periodo && textos.VariacaoRuim(no),
                    Aberta = linha.Aberta,
                    PodeAbrir = no.Filhos is not null,
                    Alternar = new RelayCommand(() => Alternar(linha)),
                    Abrir = new RelayCommand(() => abrirLinha(Detalhar(textos, linha))),
                };
            }),
        ];
    }

    private string Comparacao(TextosDaMatriz textos, NoDaMatriz no, ColunaDaMatriz coluna)
    {
        if (coluna.Tipo == TipoDeColuna.Periodo)
        {
            return _matriz!.Anterior is null ? string.Empty : $"{textos.TituloDoAnterior}: {textos.Anterior(no)} · {textos.Variacao(no)}";
        }

        return _matriz!.NoAnoAnterior(no, coluna) is { } antes
            ? $"{(coluna.Tipo == TipoDeColuna.Semana ? "mesmos dias" : "mesmo mês")} do ano anterior: {textos.Valor(antes)}"
            : string.Empty;
    }

    // Fechar uma linha aberta pelo nível geral baixa o nível, como na web.
    private void Alternar(LinhaDaMatriz linha) => mudar(e =>
    {
        var abertas = new HashSet<string>(e.Abertas);
        var nivel = e.Nivel;
        if (linha.Aberta)
        {
            abertas.Remove(linha.No.Id);
            nivel = Math.Min(nivel, linha.No.Nivel);
        }
        else
        {
            abertas.Add(linha.No.Id);
        }

        return e with { Abertas = abertas, Nivel = nivel };
    });

    private DetalheDaLinha Detalhar(TextosDaMatriz textos, LinhaDaMatriz linha)
    {
        var no = linha.No;
        var matriz = _matriz!;
        ValorDaColuna Valor(ColunaDaMatriz c)
        {
            var antes = matriz.NoAnoAnterior(no, c);
            return new(
                c.Tipo == TipoDeColuna.Periodo ? "Total · " + matriz.Periodo.Rotulo : c.Descricao,
                Texto.Reais(no.Valor(c)),
                antes is { } a ? $"ano anterior: {Texto.Reais(a)}" : string.Empty,
                no.Calculada ? null : new RelayCommand(() => abrirLancamentos(no, c)));
        }

        var resumo = $"{textos.TituloDoAnterior}: {textos.Anterior(no)} · var. R$ {textos.Diferenca(no)} · var. {textos.Variacao(no)}"
            + (textos.DoBloco(linha) is { Length: > 0 } parte ? $" · {parte} do bloco" : string.Empty)
            + $" ({textos.Unidade})" + (no.Calculada ? ". Linha calculada." : string.Empty);
        return new(
            no.Rotulo, resumo, [Valor(matriz.ColunaTotal), .. matriz.Colunas.Select(Valor)],
            no.Beneficiario is { } b ? new RelayCommand(() => abrirFicha(b)) : null);
    }

    private void MontarResultado(TextosDaMatriz textos)
    {
        TemResultado = _matriz!.TemResultado;
        if (!TemResultado)
        {
            Resultado = Acumulado = string.Empty;
            ResultadoNegativo = false;
            return;
        }

        var coluna = Escolhida();
        var valor = _matriz.Resultado(coluna.De, coluna.Ate);
        ResultadoNegativo = valor < 0;
        Resultado = textos.Valor(valor);
        Acumulado = coluna.Tipo == TipoDeColuna.Periodo
            ? string.Empty
            : "acumulado até aqui: " + textos.Valor(_matriz.Colunas.TakeWhile(c => c.De <= coluna.De).Sum(c => _matriz.Resultado(c.De, c.Ate)));
    }
}
