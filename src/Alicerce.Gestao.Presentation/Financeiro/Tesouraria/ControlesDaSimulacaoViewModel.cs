using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Os controles de "Simular": atraso, adiar, antecipar, premissas e obras terminando.</summary>
public sealed partial class ControlesDaSimulacaoViewModel : ObservableObject
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private readonly Func<SimulacaoDeCaixa> _atual;
    private readonly Action<SimulacaoDeCaixa> _aplicar;
    private ProjecaoDeCaixa? _caixa;
    private bool _montando;

    public ControlesDaSimulacaoViewModel(Func<SimulacaoDeCaixa> atual, Action<SimulacaoDeCaixa> aplicar)
    {
        (_atual, _aplicar) = (atual, aplicar);
        _montando = true;
        Pagamento = Pagamentos.Single(p => p.Chave == "30");
        _montando = false;
    }

    public IReadOnlyList<Opcao> OpcoesDeJuros { get; } =
    [
        .. Enumerable.Range(2, 9).Select(i => i / 2m)
            .Select(j => new Opcao(j.ToString(CultureInfo.InvariantCulture), Formato.Numero(j) + "% a.m.")),
    ];

    public IReadOnlyList<Opcao> Bases { get; } = [new("3", "3 meses"), new("6", "6 meses"), new("12", "12 meses")];

    public IReadOnlyList<Opcao> OpcoesDeAtrasados { get; } =
    [
        new(nameof(PagamentoDeAtrasados.Nenhum), "continuam rolando"),
        new(nameof(PagamentoDeAtrasados.MaisDeTrintaDias), "pagar os > 30 dias"),
        new(nameof(PagamentoDeAtrasados.Todos), "pagar todos"),
    ];

    public IReadOnlyList<Opcao> OpcoesDeSemanas { get; } = [new("1", "1 sem."), new("2", "2 sem."), new("4", "4 sem."), new("8", "8 sem.")];

    public IReadOnlyList<Opcao> Pagamentos { get; } =
        [new("0", "0 dias"), new("15", "15 dias"), new("30", "30 dias"), new("45", "45 dias"), new("60", "60 dias")];

    [ObservableProperty]
    public partial IReadOnlyList<Ficha> Atrasos { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Ficha> Adiamentos { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Ficha> Antecipacoes { get; set; } = [];

    [ObservableProperty]
    public partial bool MostrandoMais { get; set; }

    [ObservableProperty]
    public partial Opcao? Juros { get; set; }

    [ObservableProperty]
    public partial string MedicaoPorMes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial Opcao? Base { get; set; }

    [ObservableProperty]
    public partial Opcao? Atrasados { get; set; }

    [ObservableProperty]
    public partial Opcao? Semanas { get; set; }

    [ObservableProperty]
    public partial bool Reajustes { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemFins))]
    public partial IReadOnlyList<FimSimulado> Fins { get; set; } = [];

    [ObservableProperty]
    public partial string RotuloDasObras { get; set; } = "Obras terminando";

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Obras { get; set; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AdicionarFimCommand))]
    public partial Opcao? Obra { get; set; }

    [ObservableProperty]
    public partial DateTime PrimeiraData { get; set; }

    [ObservableProperty]
    public partial DateTime TerminaEm { get; set; }

    [ObservableProperty]
    public partial Opcao? Pagamento { get; set; }

    /// <summary>Custo único no fim da obra, em milhares de reais.</summary>
    [ObservableProperty]
    public partial string Desmobilizacao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool TiraMedicao { get; set; } = true;

    public bool TemFins => Fins.Count > 0;

    public void Montar(ProjecaoDeCaixa caixa)
    {
        var primeiraVez = _caixa is null;
        _caixa = caixa;
        var s = _atual();
        _montando = true;
        Atrasos = Fichas([0, 15, 30, 60], s.AtrasoDias, v => v == 0 ? "0" : $"{v}d", v => _atual() with { AtrasoDias = v });
        Adiamentos = Fichas([0, 1, 2, 4], s.AdiarSemanas, v => v == 0 ? "0" : $"{v}sem", v => _atual() with { AdiarSemanas = v });
        Antecipacoes = Fichas([0, 50, 100], s.AnteciparPorcento, v => $"{v}%", v => _atual() with { AnteciparPorcento = v });
        Juros = OpcoesDeJuros.FirstOrDefault(o => decimal.Parse(o.Chave!, CultureInfo.InvariantCulture) == s.JurosAoMes);
        // Enquanto se digita, o texto só é reescrito se deixou de dizer o valor em uso.
        if (LeitorDeNumero.Ler(MedicaoPorMes) != s.Premissas.Medicao || primeiraVez)
        {
            MedicaoPorMes = s.Premissas.Medicao.ToString("0.###", Cultura);
        }

        Base = Escolhida(Bases, s.Premissas.Base.ToString(CultureInfo.InvariantCulture));
        Atrasados = Escolhida(OpcoesDeAtrasados, s.Premissas.Atrasados.ToString());
        Semanas = Escolhida(OpcoesDeSemanas, s.Premissas.Semanas.ToString(CultureInfo.InvariantCulture));
        Reajustes = s.Reajustes;
        Fins = [.. s.Fins.Select(f => new FimSimulado(Descrever(caixa, f, s.Premissas.Base), new RelayCommand(
            () => _aplicar(_atual() with { Fins = [.. _atual().Fins.Where(x => x != f)] }))))];
        RotuloDasObras = "Obras terminando" + (s.Fins.Count > 0 ? $" ({s.Fins.Count})" : string.Empty);
        var anterior = Obra?.Chave;
        Obras = [.. caixa.ObrasParaSimular.Where(o => s.Fins.All(f => f.Obra != o)).Select(o => new Opcao(
            o, $"{o} · gasta {Moeda.Compacto(caixa.GastoMensalDaObra(o, s.Premissas.Base))}/mês · mede {Moeda.Compacto(caixa.MedicaoDaObra(o, s.Premissas.Base))}/mês"))];
        Obra = Obras.FirstOrDefault(o => o.Chave == anterior) ?? (Obras.Count > 0 ? Obras[0] : null);
        PrimeiraData = caixa.Dados.Hoje.ToDateTime(TimeOnly.MinValue);
        if (TerminaEm < PrimeiraData)
        {
            TerminaEm = caixa.Janela[2].De.ToDateTime(TimeOnly.MinValue);
        }

        _montando = false;
    }

    private static Opcao? Escolhida(IReadOnlyList<Opcao> opcoes, string chave) => opcoes.FirstOrDefault(o => o.Chave == chave);

    private static string Descrever(ProjecaoDeCaixa caixa, FimDeObra fim, int meses)
    {
        var regime = caixa.Regime(fim, meses);
        return $"{fim.Obra} · termina {Formato.Data(fim.Data)} · contas vencem até {Formato.Data(ProjecaoDeCaixa.CorteDoGasto(fim))}"
            + (fim.Desmobilizacao != 0 ? $" · desmobilização {Moeda.Compacto(fim.Desmobilizacao)}" : string.Empty)
            + (!fim.TiraMedicao
                ? " · ⚠ medição mantida: só faz sentido se outra obra assumir a equipe"
                : caixa.MedicaoDaObra(fim.Obra, meses) == 0 ? " · ⚠ nenhuma medição encontrada para esta obra" : string.Empty)
            + $" · depois da janela: {(regime > 0 ? "deixa de gerar" : "deixa de consumir")} {Moeda.Compacto(Math.Abs(regime))}/mês";
    }

    private List<Ficha> Fichas(int[] valores, int atual, Func<int, string> rotulo, Func<int, SimulacaoDeCaixa> mudar) =>
        [.. valores.Select(v => new Ficha(rotulo(v), v == atual, new RelayCommand(() => _aplicar(mudar(v)))))];

    // A lista de escolha anula a seleção enquanto troca as opções: isso não é uma escolha.
    private void Mudar(Opcao? escolhida, Func<SimulacaoDeCaixa, string, SimulacaoDeCaixa> mudar)
    {
        if (!_montando && escolhida?.Chave is { } chave)
        {
            _aplicar(mudar(_atual(), chave));
        }
    }

    partial void OnJurosChanged(Opcao? value) =>
        Mudar(value, (s, c) => s with { JurosAoMes = decimal.Parse(c, CultureInfo.InvariantCulture) });

    partial void OnBaseChanged(Opcao? value) =>
        Mudar(value, (s, c) => s with { Premissas = s.Premissas with { Base = int.Parse(c, CultureInfo.InvariantCulture) } });

    partial void OnAtrasadosChanged(Opcao? value) =>
        Mudar(value, (s, c) => s with { Premissas = s.Premissas with { Atrasados = Enum.Parse<PagamentoDeAtrasados>(c) } });

    partial void OnSemanasChanged(Opcao? value) =>
        Mudar(value, (s, c) => s with { Premissas = s.Premissas with { Semanas = int.Parse(c, CultureInfo.InvariantCulture) } });

    partial void OnMedicaoPorMesChanged(string value)
    {
        // Em branco vale zero, como na web; texto que não é número não muda nada.
        if (!_montando && LeitorDeNumero.Ler(value) is { } medicao and >= 0 && medicao != _atual().Premissas.Medicao)
        {
            var s = _atual();
            _aplicar(s with { Premissas = s.Premissas with { Medicao = medicao } });
        }
    }

    partial void OnReajustesChanged(bool value)
    {
        if (!_montando)
        {
            _aplicar(_atual() with { Reajustes = value });
        }
    }

    [RelayCommand]
    private void AlternarMais() => MostrandoMais = !MostrandoMais;

    private bool PodeAdicionar() => Obra is not null;

    [RelayCommand(CanExecute = nameof(PodeAdicionar))]
    private void AdicionarFim()
    {
        if (Obra?.Chave is not { } obra || _caixa is null)
        {
            return;
        }

        var fim = new FimDeObra(
            obra, DateOnly.FromDateTime(TerminaEm), TiraMedicao,
            int.Parse(Pagamento?.Chave ?? "30", CultureInfo.InvariantCulture),
            Math.Max(0, LeitorDeNumero.Ler(Desmobilizacao) ?? 0) * 1_000);
        _aplicar(_atual() with { Fins = [.. _atual().Fins, fim] });
    }
}
