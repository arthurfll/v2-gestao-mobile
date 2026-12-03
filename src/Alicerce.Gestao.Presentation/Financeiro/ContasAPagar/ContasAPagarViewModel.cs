using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Financeiro › Contas a pagar (docs/telas/contaspagar.md).</summary>
public sealed partial class ContasAPagarViewModel : TelaViewModel
{
    private readonly ILeitorDasContasAPagar _leitor;
    private ModeloDasContasAPagar? _modelo;

    public ContasAPagarViewModel(ILeitorDasContasAPagar leitor)
    {
        _leitor = leitor;
        Agenda = new(Abrir);
        Divida = new(Abrir);
        MontarAbas();
    }

    public AgendaViewModel Agenda { get; }

    public DividaViewModel Divida { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(NaAgenda), nameof(NaDivida), nameof(ResumoDaAgenda), nameof(ListaDaAgenda), nameof(ResumoDaDivida), nameof(ListaDaDivida))]
    public partial bool EmDivida { get; set; }

    /// <summary>A aba da lista ("Expandir tabela" da web).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ResumoDaAgenda), nameof(ListaDaAgenda), nameof(ResumoDaDivida), nameof(ListaDaDivida))]
    public partial bool NaLista { get; set; }

    public bool NaAgenda => !EmDivida;

    public bool NaDivida => EmDivida;

    public bool ResumoDaAgenda => !EmDivida && !NaLista;

    public bool ListaDaAgenda => !EmDivida && NaLista;

    public bool ResumoDaDivida => EmDivida && !NaLista;

    public bool ListaDaDivida => EmDivida && NaLista;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Visoes { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Abas { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemFicha))]
    public partial Ficha? Ficha { get; set; }

    public bool TemFicha => Ficha is not null;

    [ObservableProperty]
    public partial bool TemCentrosFora { get; set; }

    [ObservableProperty]
    public partial string RotuloDosCentrosFora { get; set; } = string.Empty;

    /// <summary>Botão voltar do aparelho: fecha o detalhe e os filtros antes de sair da tela.</summary>
    public override bool Voltar()
    {
        if (TemFicha)
        {
            Ficha = null;
            return true;
        }

        if (Agenda.Filtros.Abertos)
        {
            Agenda.Filtros.Abertos = false;
            return true;
        }

        return false;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await _leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _modelo = new(resposta.Valor);
        Agenda.Receber(_modelo);
        Divida.Receber(_modelo);
        var fora = _modelo.Dados.CentrosExcluidos;
        TemCentrosFora = fora.Count > 0;
        RotuloDosCentrosFora = $"ⓘ Filtro: {fora.Count} {Escrita.Plural(fora.Count, "centro", "centros")} fora";
        MontarAbas();
        TemDados = true;
    }

    partial void OnEmDividaChanged(bool value) => MontarAbas();

    partial void OnNaListaChanged(bool value) => MontarAbas();

    private void Abrir(Ficha ficha) => Ficha = ficha;

    [RelayCommand]
    private void FecharFicha() => Ficha = null;

    [RelayCommand]
    private void VerCentrosFora() => Ficha = new(
        "Filtro do Administrador",
        [
            new("Estes centros não entram nos números", string.Join("\n", _modelo!.Dados.CentrosExcluidos.Select(c => "· " + c))),
            new("Também ficam fora", "Lançamentos internos (entre empresas do grupo, crédito/débito de impostos)."),
        ],
        string.Empty, []);

    [RelayCommand]
    private void VerTitulos() => NaLista = true;

    private void MontarAbas()
    {
        Visoes =
        [
            new("Agenda de pagamentos", !EmDivida, new RelayCommand(() => EmDivida = false)),
            new("Empréstimos e financiamentos", EmDivida, new RelayCommand(() => EmDivida = true)),
        ];
        Abas =
        [
            new("Resumo", !NaLista, new RelayCommand(() => NaLista = false)),
            new(EmDivida ? "Contratos" : "Títulos", NaLista, new RelayCommand(() => NaLista = true)),
        ];
    }
}
