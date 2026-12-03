using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Cartões e os dois gráficos.</summary>
public sealed partial class ResumoDoFluxoViewModel(Action<Func<EstadoDoFluxo, EstadoDoFluxo>> mudar) : ObservableObject
{
    private AnaliseDoFluxo? _analise;
    private IReadOnlyList<MesDoFluxo> _meses = [];
    private DateOnly? _mes;
    private int _ponto = -1;

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorViewModel> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoMensal { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Legenda> LegendasDoMensal { get; set; } = [];

    [ObservableProperty]
    public partial GraficoDeColunas Mensal { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    public partial string RotuloDaComparacao { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMes))]
    public partial Detalhe? DetalheDoMes { get; set; }

    public bool TemMes => DetalheDoMes is not null;

    [ObservableProperty]
    public partial bool PodeFiltrarOMes { get; set; }

    [ObservableProperty]
    public partial string RotuloDoFiltroDoMes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TituloDoAcumulado { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> EscolhasDoAcumulado { get; set; } = [];

    [ObservableProperty]
    public partial bool TemEscolhaDoAcumulado { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Legenda> LegendasDoAcumulado { get; set; } = [];

    [ObservableProperty]
    public partial GraficoDeLinhas Acumulado { get; set; } = GraficoDeLinhas.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemPonto))]
    public partial Detalhe? DetalheDoPonto { get; set; }

    public bool TemPonto => DetalheDoPonto is not null;

    public void Montar(AnaliseDoFluxo analise)
    {
        _analise = analise;
        var textos = new TextosDoFluxo(analise);
        var abertos = Indicadores.Select(i => i.Aberto).ToList();
        var indicadores = textos.Indicadores();
        for (var i = 0; i < Math.Min(abertos.Count, indicadores.Count); i++)
        {
            indicadores[i].Aberto = abertos[i] && indicadores[i].TemDetalhe;
        }

        Indicadores = indicadores;
        MontarMensal(analise, textos);
        MontarAcumulado(analise, textos);
    }

    [RelayCommand]
    private void SelecionarMes(int indice)
    {
        var mes = _meses[indice].Mes;
        _mes = _mes == mes ? null : mes;
        MontarMensal(_analise!, new(_analise!));
    }

    /// <summary>Na web, clicar no mês filtra a tela por ele; tocar de novo volta ao ano.</summary>
    [RelayCommand]
    private void FiltrarOMes()
    {
        if (_mes is not { } mes || _analise!.Estado.Ano is null)
        {
            return;
        }

        mudar(e => e with
        {
            Periodo = e.Periodo.Tipo == TipoDePeriodo.Mes && e.Periodo.Numero == mes.Month
                ? PeriodoEscolhido.AnoAteHoje
                : new(TipoDePeriodo.Mes, mes.Month),
        });
    }

    [RelayCommand]
    private void SelecionarPonto(int indice)
    {
        _ponto = _ponto == indice ? -1 : indice;
        MontarAcumulado(_analise!, new(_analise!));
    }

    [RelayCommand]
    private void Comparar() => mudar(e => e with { CompararAnoAnterior = !e.CompararAnoAnterior });

    private void MontarMensal(AnaliseDoFluxo analise, TextosDoFluxo textos)
    {
        var estado = analise.Estado;
        var filtrada = estado.FiltroDeDespesa;
        _meses = analise.Meses();
        var inteiro = estado.Ano is null || estado.Periodo.Tipo == TipoDePeriodo.AnoAteHoje;
        decimal Altura(MesDoFluxo m) => filtrada ? m.Saidas : Math.Max(m.Entradas, m.Saidas);
        IReadOnlyList<Segmento> Partes(MesDoFluxo m)
        {
            if (filtrada)
            {
                return [new(m.Saidas, CoresDoFluxo.Do(BlocoDeSaida.Operacional))];
            }

            // Como no Power BI: o cinza é a parte em que entradas e saídas se igualam; por cima, o que sobrou.
            return
            [
                new(Math.Min(m.Entradas, m.Saidas), CoresDoFluxo.Igual),
                new(Math.Abs(m.Resultado), m.Resultado > 0 ? CoresDoFluxo.EntrouMais : CoresDoFluxo.SaiuMais),
            ];
        }

        var selecionado = _mes is { } escolhido ? _meses.ToList().FindIndex(m => m.Mes == escolhido) : -1;
        TituloDoMensal = textos.TituloDoMensal;
        LegendasDoMensal = filtrada
            ? [new("saídas filtradas", CoresDoFluxo.Do(BlocoDeSaida.Operacional))]
            :
            [
                new("entradas = saídas", CoresDoFluxo.Igual), new("entrou a mais", CoresDoFluxo.EntrouMais),
                new("saiu a mais", CoresDoFluxo.SaiuMais),
            ];
        Mensal = new(
            [
                .. _meses.Select(m => new Coluna(
                    estado.Ano is null ? Texto.Mes(m.Mes) : TextosDoFluxo.NomeDoMes(m.Mes.Month) + (m.Mes == analise.Modelo.MesCorrente ? "*" : string.Empty),
                    Partes(m),
                    // Os meses fora do período escolhido ficam apagados.
                    Parcial: !inteiro && (m.Mes < new DateOnly(analise.Periodo.De.Year, analise.Periodo.De.Month, 1) || m.Mes > analise.Periodo.Ate),
                    Marcador: m.Anterior is { } a ? Altura(a) : null)),
            ],
            $"{TituloDoMensal}: " + string.Join("; ", _meses.Where(m => m.Entradas != 0 || m.Saidas != 0).Select(m => filtrada
                ? $"{Texto.Mes(m.Mes)} {Moeda.Compacto(m.Saidas)}"
                : $"{Texto.Mes(m.Mes)} {(m.Resultado < 0 ? "saiu a mais" : "entrou a mais")} {Moeda.Compacto(Math.Abs(m.Resultado))}")),
            selecionado);
        RotuloDaComparacao = (estado.CompararAnoAnterior ? "✓ " : string.Empty) + "Comparar com o ano anterior";
        DetalheDoMes = selecionado < 0 ? null : textos.DetalheDoMes(_meses[selecionado]);
        PodeFiltrarOMes = selecionado >= 0 && estado.Ano is not null && _meses[selecionado].Mes <= analise.Modelo.MesCorrente;
        RotuloDoFiltroDoMes = selecionado >= 0 && estado.Periodo.Tipo == TipoDePeriodo.Mes && estado.Periodo.Numero == _meses[selecionado].Mes.Month
            ? "Voltar ao ano"
            : "Ver só este mês";
    }

    private void MontarAcumulado(AnaliseDoFluxo analise, TextosDoFluxo textos)
    {
        var estado = analise.Estado;
        var acumulado = analise.Acumulado();
        var ano = acumulado.Ano.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var anterior = (acumulado.Ano - 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        TituloDoAcumulado = textos.TituloDoAcumulado;
        TemEscolhaDoAcumulado = !estado.FiltroDeDespesa;
        EscolhasDoAcumulado =
        [
            new("Total", !estado.AcumuladoOperacional, new RelayCommand(() => mudar(e => e with { AcumuladoOperacional = false }))),
            new("Só operacional", estado.AcumuladoOperacional, new RelayCommand(() => mudar(e => e with { AcumuladoOperacional = true }))),
        ];
        LegendasDoAcumulado = acumulado.Anterior.Count > 0
            ? [new(ano, CoresDoFluxo.AnoAtual), new(anterior + " (tracejada)", CoresDoFluxo.AnoAnterior)]
            : [new(ano, CoresDoFluxo.AnoAtual)];
        List<SerieDeLinha> series = [new(acumulado.Atual, CoresDoFluxo.AnoAtual)];
        if (acumulado.Anterior.Count > 0)
        {
            series.Insert(0, new(acumulado.Anterior, CoresDoFluxo.AnoAnterior, true));
        }

        string Final(IReadOnlyList<decimal> serie) => serie.Count == 0 ? "sem dados" : Texto.Reais(serie[^1]);
        Acumulado = new(
            [.. Enumerable.Range(1, 12).Select(TextosDoFluxo.NomeDoMes)], series,
            $"{TituloDoAcumulado}: {ano} {Final(acumulado.Atual)}"
                + (acumulado.Anterior.Count > 0 ? $"; {anterior} {Final(acumulado.Anterior)}" : string.Empty),
            !estado.FiltroDeDespesa, _ponto);
        DetalheDoPonto = _ponto < 0 || (_ponto >= acumulado.Atual.Count && _ponto >= acumulado.Anterior.Count)
            ? null
            : textos.DetalheDoAcumulado(acumulado, _ponto);
    }
}
