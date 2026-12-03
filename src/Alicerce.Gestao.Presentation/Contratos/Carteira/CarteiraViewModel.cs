using System.Windows.Input;
using Alicerce.Gestao.Application.Contratos.Carteira;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Carteira;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using Alicerce.Gestao.Presentation.Contratos.PorObra;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.Carteira;

/// <summary>Contratos › Carteira (docs/telas/carteira.md).</summary>
public sealed partial class CarteiraViewModel : TelaViewModel
{
    private readonly ILeitorDoPainelDeContratos _leitor;
    private readonly ILeitorDoMapaDoCeara _leitorDoMapa;
    private readonly bool _podeAbrirObra;
    private ModeloDeContratos? _modelo;
    private AnaliseDaCarteira? _analise;
    private MapaProjetado _mapa = MapaProjetado.Vazio;
    private SituacaoDaCarteira _situacao = SituacaoDaCarteira.Ativos;
    private int? _noMapa;

    public CarteiraViewModel(ILeitorDoPainelDeContratos leitor, ILeitorDoMapaDoCeara mapa, bool podeAbrirObra)
    {
        _leitor = leitor;
        _leitorDoMapa = mapa;
        _podeAbrirObra = podeAbrirObra;
        Situacoes =
        [
            Situacao(SituacaoDaCarteira.Ativos, "Ativos"),
            Situacao(SituacaoDaCarteira.Finalizados, "Finalizados"),
            Situacao(SituacaoDaCarteira.Todos, "Todos"),
        ];
        Situacoes[0].Selecionada = true;
    }

    public IReadOnlyList<OpcaoDeSituacao> Situacoes { get; }

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorDeContratos> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoMapa { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DesenhoDoMapa Mapa { get; set; } = DesenhoDoMapa.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemSelecaoNoMapa), nameof(PodeAbrirDoMapa))]
    public partial Detalhe? DetalheDoMapa { get; set; }

    [ObservableProperty]
    public partial string TituloDaCarteira { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemContratos))]
    public partial IReadOnlyList<ItemDeContratos> Contratos { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemConcluidos))]
    public partial IReadOnlyList<ItemDeContratos> Concluidos { get; set; } = [];

    [ObservableProperty]
    public partial string ValorDosConcluidos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TituloDosReajustes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Reajustes { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDasProtocoladas { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Protocoladas { get; set; } = [];

    /// <summary>A obra aberta por cima da carteira (na web, a troca para Por obra).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ObraAberta))]
    public partial PorObraViewModel? Obra { get; set; }

    public bool ObraAberta => Obra is not null;

    public bool SemContratos => Contratos.Count == 0;

    public bool TemConcluidos => Concluidos.Count > 0;

    public bool TemSelecaoNoMapa => DetalheDoMapa is not null;

    public bool PodeAbrirDoMapa => TemSelecaoNoMapa && _podeAbrirObra;

    public override bool Voltar()
    {
        if (Obra is null)
        {
            return false;
        }

        Obra = null;
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await _leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        // Sem o mapa a carteira continua de pé, como na web.
        if (_mapa.Municipios.Count == 0 && await _leitorDoMapa.ObterAsync(cancelamento) is { Sucesso: true } mapa)
        {
            _mapa = new MapaProjetado(mapa.Valor);
        }

        _modelo = new ModeloDeContratos(resposta.Valor);
        Montar();
        TemDados = true;
    }

    private OpcaoDeSituacao Situacao(SituacaoDaCarteira situacao, string rotulo) =>
        new(situacao, rotulo, new RelayCommand(() =>
        {
            _situacao = situacao;
            foreach (var opcao in Situacoes)
            {
                opcao.Selecionada = opcao.Situacao == situacao;
            }

            if (_modelo is not null)
            {
                Montar();
            }
        }));

    private void Montar()
    {
        var analise = _analise = new AnaliseDaCarteira(_modelo!, _situacao);
        var textos = new TextosDaCarteira(analise);
        Manchete = textos.Manchete;
        Indicadores = textos.Indicadores();
        TituloDoMapa = textos.TituloDoMapa;
        TituloDaCarteira = textos.TituloDaCarteira;
        Contratos = Abertos.Manter(Contratos, [.. analise.Ordenados.Select(k => textos.Contrato(k, Abrir))]);
        ValorDosConcluidos = textos.ValorDosConcluidos;
        Concluidos = Abertos.Manter(Concluidos, [.. analise.ConcluidosNaLista.Select(k => textos.Concluido(k, Abrir))]);
        TituloDosReajustes = textos.TituloDosReajustes;
        Reajustes = Abertos.Manter(Reajustes, [.. analise.Reajustes().Select(g => textos.Reajuste(g, Abrir))]);
        TituloDasProtocoladas = textos.TituloDasProtocoladas;
        Protocoladas = Abertos.Manter(Protocoladas, textos.PorUnidade());
        MontarMapa();
    }

    private void MontarMapa()
    {
        var analise = _analise!;
        var pontos = analise.NoMapa();
        var selecionado = pontos.FirstOrDefault(p => p.Contrato.Id == _noMapa);
        var maior = analise.Visiveis.Select(k => k.Saldo ?? 0).Append(1).Max();
        var bolhas = new List<BolhaDoMapa>();
        foreach (var ponto in pontos)
        {
            var k = ponto.Contrato;
            if (_mapa.CentroDe(k.Cidades) is { } centro)
            {
                bolhas.Add(new(
                    k.Id, centro, 4 + (14 * Math.Sqrt((double)((k.Saldo ?? 0) / maior))), CoresDeContratos.DoNivel(ponto.Nivel),
                    k.Id == _noMapa, k.Nome));
            }
        }

        Mapa = new(
            _mapa,
            analise.MunicipiosComObra(),
            selecionado is null
                ? new HashSet<string>()
                : selecionado.Contrato.Cidades.Select(NomeDeMunicipio.Normalizar).ToHashSet(StringComparer.Ordinal),
            bolhas,
            $"Mapa do Ceará. {TituloDoMapa}. Os mesmos contratos estão na lista abaixo.");
        DetalheDoMapa = selecionado is null ? null : new TextosDaCarteira(analise).DoMapa(selecionado);
    }

    [RelayCommand]
    private void SelecionarNoMapa(int contrato)
    {
        _noMapa = _noMapa == contrato ? null : contrato;
        MontarMapa();
    }

    [RelayCommand]
    private void AbrirDoMapa()
    {
        if (_noMapa is { } contrato)
        {
            Abrir(contrato)?.Execute(null);
        }
    }

    [RelayCommand]
    private void FecharObra() => Obra = null;

    // Sem permissão para Por obra, a linha não oferece abrir.
    private ICommand? Abrir(int contrato) => _podeAbrirObra
        ? new AsyncRelayCommand(() =>
        {
            var obra = new PorObraViewModel(_leitor, contrato);
            Obra = obra;
            return obra.AtivarAsync();
        })
        : null;
}
