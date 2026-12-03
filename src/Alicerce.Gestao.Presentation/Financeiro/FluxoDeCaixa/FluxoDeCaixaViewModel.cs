using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Financeiro › Fluxo de caixa (docs/telas/fluxo.md).</summary>
public sealed partial class FluxoDeCaixaViewModel : TelaViewModel
{
    private const int LancamentosNaTela = 500;

    private readonly ILeitorDoFluxoDeCaixa _leitor;
    private ModeloDoFluxo? _modelo;
    private EstadoDoFluxo? _estado;
    private AnaliseDoFluxo? _analise;

    public FluxoDeCaixaViewModel(ILeitorDoFluxoDeCaixa leitor)
    {
        _leitor = leitor;
        Periodo = new(() => _estado!, Mudar);
        Filtros = new(() => _estado!, Mudar, AbrirFicha);
        Resumo = new(Mudar);
        Detalhamento = new(
            () => _estado!, Mudar, linha => Linha = linha, AbrirLancamentos, AbrirFicha);
        MontarAbas();
    }

    public PeriodoDoFluxoViewModel Periodo { get; }

    public FiltrosDoFluxoViewModel Filtros { get; }

    public ResumoDoFluxoViewModel Resumo { get; }

    public DetalhamentoViewModel Detalhamento { get; }

    public EstadoDoFluxo? Estado => _estado;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoResumo))]
    public partial bool NoDetalhamento { get; set; }

    public bool NoResumo => !NoDetalhamento;

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Abas { get; set; } = [];

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Ligados { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool TemLigados { get; set; }

    [ObservableProperty]
    public partial string BotaoDeFiltros { get; set; } = "Filtros";

    [ObservableProperty]
    public partial bool Explicando { get; set; }

    [ObservableProperty]
    public partial string Explicacao { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemLinha))]
    public partial DetalheDaLinha? Linha { get; set; }

    public bool TemLinha => Linha is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemGaveta))]
    public partial GavetaDoFluxo? Gaveta { get; set; }

    public bool TemGaveta => Gaveta is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemFicha))]
    public partial FichaNaTela? Ficha { get; set; }

    public bool TemFicha => Ficha is not null;

    /// <summary>Botão voltar do aparelho: fecha o que está por cima, de dentro para fora.</summary>
    public override bool Voltar()
    {
        if (TemFicha)
        {
            Ficha = null;
        }
        else if (TemGaveta)
        {
            Gaveta = null;
        }
        else if (TemLinha)
        {
            Linha = null;
        }
        else if (Filtros.Abertos)
        {
            Filtros.Abertos = false;
        }
        else if (Periodo.Escolhendo)
        {
            Periodo.Escolhendo = false;
        }
        else
        {
            return false;
        }

        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await _leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _modelo = new(resposta.Valor);
        _estado ??= EstadoDoFluxo.Inicial(_modelo.Hoje);
        var fora = resposta.Valor.CentrosExcluidos;
        Explicacao = "Aqui entra só o dinheiro que entrou e saiu do grupo (Alicerce + V2). Ficam fora: transferências e aluguéis "
            + "internos entre as empresas, o “crédito de impostos” da obra para a Matriz e o imposto por nota lançado na obra "
            + "(quem paga é a guia da Matriz). Por isso as “Outras receitas” do Power BI quase somem aqui e o “Valor pago” é menor. "
            + "As regras estão em Administração › Filtros e regras."
            + (fora.Count > 0 ? "\n\nCentros fora dos números (filtro do Administrador): " + string.Join(", ", fora) + "." : string.Empty);
        Montar();
        TemDados = true;
    }

    private void Mudar(Func<EstadoDoFluxo, EstadoDoFluxo> mudanca)
    {
        if (_estado is null)
        {
            return;
        }

        _estado = mudanca(_estado);
        // O que estava aberto por cima foi calculado com o estado anterior.
        Linha = null;
        Gaveta = null;
        Montar();
    }

    private void Montar()
    {
        _analise = new(_modelo!, _estado!);
        var textos = new TextosDoFluxo(_analise);
        Manchete = textos.Manchete;
        Periodo.Sincronizar(_analise);
        Filtros.Sincronizar(_modelo!);
        Resumo.Montar(_analise);
        Detalhamento.Montar(_analise);
        var e = _estado!;
        string?[] ligados =
        [
            e.Beneficiario is { } b ? _modelo!.Nome(b) : null,
            e.Periodo.Tipo != TipoDePeriodo.AnoAteHoje && e.Ano is not null ? _analise.Periodo.Rotulo : null,
            e.Obra is { } o ? Filtros.Obra?.Rotulo ?? o : null,
            e.Tipo is { } t ? TiposDeDespesa.Nome(t) : null,
            e.Grupo,
            e.Erp is { } erp ? ErpsDoFluxo.Nome(erp) : null,
        ];
        var lista = ligados.OfType<string>().ToList();
        Ligados = string.Join(" · ", lista);
        TemLigados = lista.Count > 0;
        var daBarra = new[] { e.Obra, e.Tipo, e.Grupo, e.Beneficiario }.Count(v => v is not null);
        BotaoDeFiltros = daBarra > 0 ? $"Filtros ({daBarra})" : "Filtros";
    }

    private void AbrirLancamentos(NoDaMatriz no, ColunaDaMatriz coluna)
    {
        var lancamentos = LancamentoDoFluxo.De(_modelo!, no, coluna);
        Gaveta = new(
            TextosDaMatriz.TituloDosLancamentos(no, coluna, lancamentos),
            lancamentos.Count > LancamentosNaTela ? $"Mostrando {LancamentosNaTela} de {lancamentos.Count}." : string.Empty,
            [
                .. lancamentos.Take(LancamentosNaTela).Select(l => new ItemDeLancamento(
                    Formato.Data(l.Data), l.Nome, TextosDaMatriz.ValorDoLancamento(l),
                    string.Join(" · ", new[] { l.Tipo, l.Obra, l.Grupo, l.Numero, l.Erp }.Where(t => t.Length > 0)),
                    l.Historico, l.Entrada,
                    l.Beneficiario is { } b ? new RelayCommand(() => AbrirFicha(b)) : null)),
            ]);
    }

    private void AbrirFicha(string beneficiario) =>
        Ficha = FichaNaTela.De(_modelo!, new(_modelo!, beneficiario, _analise!.Periodo));

    partial void OnNoDetalhamentoChanged(bool value) => MontarAbas();

    private void MontarAbas() => Abas =
    [
        new("Resumo", !NoDetalhamento, new RelayCommand(() => NoDetalhamento = false)),
        new("Detalhamento", NoDetalhamento, new RelayCommand(() => NoDetalhamento = true)),
    ];

    [RelayCommand]
    private void Explicar() => Explicando = !Explicando;

    [RelayCommand]
    private void LimparTudo() => Mudar(e => e with
    {
        Obra = null,
        Tipo = null,
        Grupo = null,
        Beneficiario = null,
        Erp = null,
        Periodo = PeriodoEscolhido.AnoAteHoje,
    });

    [RelayCommand]
    private void FecharLinha() => Linha = null;

    [RelayCommand]
    private void FecharGaveta() => Gaveta = null;

    [RelayCommand]
    private void FecharFicha() => Ficha = null;
}
