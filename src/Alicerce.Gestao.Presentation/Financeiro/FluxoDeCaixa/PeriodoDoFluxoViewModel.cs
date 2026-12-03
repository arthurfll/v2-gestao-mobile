using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Ano, ERP e período.</summary>
public sealed partial class PeriodoDoFluxoViewModel(
    Func<EstadoDoFluxo> estado, Action<Func<EstadoDoFluxo, EstadoDoFluxo>> mudar) : ObservableObject
{
    private bool _montando;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Anos { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Erps { get; set; } = [];

    [ObservableProperty]
    public partial string Rotulo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool PodeEscolher { get; set; }

    [ObservableProperty]
    public partial bool Escolhendo { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Meses { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Trimestres { get; set; } = [];

    [ObservableProperty]
    public partial DateTime? De { get; set; }

    [ObservableProperty]
    public partial DateTime? Ate { get; set; }

    public void Sincronizar(AnaliseDoFluxo analise)
    {
        var modelo = analise.Modelo;
        var atual = analise.Estado;
        var periodo = atual.Periodo;
        _montando = true;
        Anos =
        [
            .. modelo.Anos.Reverse().Select(a => new Escolha(a.ToString(System.Globalization.CultureInfo.InvariantCulture), atual.Ano == a,
                new RelayCommand(() => TrocarAno(a)))),
            new("Todos", atual.Ano is null, new RelayCommand(() => TrocarAno(null))),
        ];
        Erps =
        [
            .. new (string? Chave, string Nome)[] { (null, "Ambos"), (ErpsDoFluxo.G90, "G90"), (ErpsDoFluxo.Informakon, "Informakon") }
                .Select(e => new Escolha(e.Nome, atual.Erp == e.Chave, new RelayCommand(() => mudar(x => x with { Erp = e.Chave })))),
        ];
        PodeEscolher = atual.Ano is not null;
        Escolhendo &= PodeEscolher;
        Rotulo = "Período: " + (periodo.Tipo == TipoDePeriodo.AnoAteHoje || atual.Ano is null
            ? atual.Ano == modelo.Hoje.Year ? "ano até hoje" : atual.Ano is null ? "todos" : "ano inteiro"
            : analise.Periodo.Rotulo);
        bool Futuro(int mes) => atual.Ano is { } a && new DateOnly(a, mes, 1) > modelo.MesCorrente;
        Meses =
        [
            .. Enumerable.Range(1, 12).Where(m => !Futuro(m)).Select(m => new Escolha(
                TextosDoFluxo.NomeDoMes(m), periodo.Tipo == TipoDePeriodo.Mes && periodo.Numero == m,
                new RelayCommand(() => Escolher(new(TipoDePeriodo.Mes, m))))),
        ];
        Trimestres =
        [
            .. Enumerable.Range(1, 4).Where(q => !Futuro(((q - 1) * 3) + 1)).Select(q => new Escolha(
                $"{q}º trim", periodo.Tipo == TipoDePeriodo.Trimestre && periodo.Numero == q,
                new RelayCommand(() => Escolher(new(TipoDePeriodo.Trimestre, q))))),
        ];
        De = periodo.Tipo == TipoDePeriodo.Livre ? periodo.De?.ToDateTime(TimeOnly.MinValue) : null;
        Ate = periodo.Tipo == TipoDePeriodo.Livre ? periodo.Ate?.ToDateTime(TimeOnly.MinValue) : null;
        _montando = false;
    }

    partial void OnDeChanged(DateTime? value) => Livre();

    partial void OnAteChanged(DateTime? value) => Livre();

    [RelayCommand]
    private void Alternar() => Escolhendo = PodeEscolher && !Escolhendo;

    [RelayCommand]
    private void AnoInteiro() => Escolher(PeriodoEscolhido.AnoAteHoje);

    private void TrocarAno(int? ano) => mudar(e => e with { Ano = ano, Periodo = PeriodoEscolhido.AnoAteHoje });

    private void Escolher(PeriodoEscolhido periodo)
    {
        Escolhendo = false;
        mudar(e => e with { Periodo = periodo });
    }

    private void Livre()
    {
        if (_montando || (De is null && Ate is null && estado().Periodo.Tipo != TipoDePeriodo.Livre))
        {
            return;
        }

        mudar(e => e with
        {
            Periodo = new(
                TipoDePeriodo.Livre,
                De: De is { } de ? DateOnly.FromDateTime(de) : null,
                Ate: Ate is { } ate ? DateOnly.FromDateTime(ate) : null),
        });
    }
}
