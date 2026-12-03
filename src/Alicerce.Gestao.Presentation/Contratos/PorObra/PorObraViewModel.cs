using System.Globalization;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.PorObra;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.PorObra;

/// <summary>Contratos › Por obra (docs/telas/porobra.md).</summary>
/// <param name="contratoInicial">O contrato escolhido na Carteira; nulo abre o que tem mais a receber.</param>
public sealed partial class PorObraViewModel(ILeitorDoPainelDeContratos leitor, int? contratoInicial = null) : TelaViewModel
{
    // Quantas pendências e recebimentos a web mostra; aqui o resto abre por botão.
    private const int PendenciasNaTela = 8;
    private const int RecebimentosNaTela = 4;

    private ModeloDeContratos? _modelo;
    private int? _contrato = contratoInicial;
    private int _obra;
    private bool _montando;
    private int _coluna = -1;
    private int _mes = -1;
    private bool _todasAsPendencias;
    private bool _todosOsRecebimentos;
    private IReadOnlyList<ItemDeContratos> _pendencias = [];
    private IReadOnlyList<ItemDeContratos> _recebimentos = [];

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeContrato { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Contrato { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeObra { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Obra { get; set; }

    [ObservableProperty]
    public partial bool TemVariasObras { get; set; }

    [ObservableProperty]
    public partial bool SemContratos { get; set; }

    [ObservableProperty]
    public partial bool TemContrato { get; set; }

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorDeContratos> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDasMedicoes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial GraficoDeMedicoes Medicoes { get; set; } = GraficoDeMedicoes.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemColuna))]
    public partial Detalhe? DetalheDaColuna { get; set; }

    [ObservableProperty]
    public partial string Identificacao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Erp { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemAviso))]
    public partial string? Aviso { get; set; }

    [ObservableProperty]
    public partial string TituloDoLado { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Etapas { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemPendencias))]
    public partial IReadOnlyList<ItemDeContratos> Pendencias { get; set; } = [];

    [ObservableProperty]
    public partial bool HaMaisPendencias { get; set; }

    [ObservableProperty]
    public partial string RotuloDasPendencias { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemRecebimentos))]
    public partial IReadOnlyList<ItemDeContratos> Recebimentos { get; set; } = [];

    [ObservableProperty]
    public partial bool HaMaisRecebimentos { get; set; }

    [ObservableProperty]
    public partial string RotuloDosRecebimentos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TituloDoAcumulado { get; set; } = string.Empty;

    [ObservableProperty]
    public partial GraficoAcumulado Acumulado { get; set; } = GraficoAcumulado.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMes))]
    public partial Detalhe? DetalheDoMes { get; set; }

    public bool TemColuna => DetalheDaColuna is not null;

    public bool TemMes => DetalheDoMes is not null;

    public bool TemAviso => Aviso is not null;

    public bool TemPendencias => Pendencias.Count > 0;

    public bool SemRecebimentos => Recebimentos.Count == 0;

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _modelo = new ModeloDeContratos(resposta.Valor);
        MontarEscolhas();
        Montar();
        TemDados = true;
    }

    partial void OnContratoChanged(Opcao? value)
    {
        // A lista de escolha anula a seleção enquanto troca as opções: isso não é uma escolha.
        if (_montando || value?.Chave is not { } chave || Numero(chave) == _contrato)
        {
            return;
        }

        _contrato = Numero(chave);
        _obra = 0;
        _coluna = _mes = -1;
        _todasAsPendencias = _todosOsRecebimentos = false;
        MontarEscolhas();
        Montar();
    }

    partial void OnObraChanged(Opcao? value)
    {
        if (_montando || value is null)
        {
            return;
        }

        _obra = value.Chave is { } chave ? Numero(chave) : 0;
        _coluna = _mes = -1;
        Montar();
    }

    private static int Numero(string chave) => int.Parse(chave, CultureInfo.InvariantCulture);

    private static string Chave(int numero) => numero.ToString(CultureInfo.InvariantCulture);

    [RelayCommand]
    private void SelecionarColuna(int indice)
    {
        _coluna = _coluna == indice ? -1 : indice;
        Montar();
    }

    [RelayCommand]
    private void SelecionarMes(int indice)
    {
        _mes = _mes == indice ? -1 : indice;
        Montar();
    }

    [RelayCommand]
    private void AlternarPendencias()
    {
        _todasAsPendencias = !_todasAsPendencias;
        MostrarListas();
    }

    [RelayCommand]
    private void AlternarRecebimentos()
    {
        _todosOsRecebimentos = !_todosOsRecebimentos;
        MostrarListas();
    }

    private void MontarEscolhas()
    {
        var modelo = _modelo!;
        _contrato = AnaliseDaObra.ContratoInicial(modelo, _contrato);
        _montando = true;
        var contratos = AnaliseDaObra.ContratosComMedicao(modelo).ToList();
        if (_contrato is { } id && modelo.Contrato(id) is { } atual && !contratos.Contains(atual))
        {
            contratos.Insert(0, atual);
        }

        OpcoesDeContrato = [.. contratos.Select(k => new Opcao(
            Chave(k.Id),
            (k.Alerta is null ? string.Empty : "⚠ ") + k.Nome + (k.Concluido ? " (concluído · a receber)" : string.Empty)))];
        Contrato = OpcoesDeContrato.FirstOrDefault(o => _contrato is { } c && o.Chave == Chave(c));
        var obras = modelo.Dados.Obras.Where(o => o.Contrato == _contrato).ToList();
        TemVariasObras = obras.Count > 1;
        OpcoesDeObra = TemVariasObras
            ? [new(null, $"Todas as {obras.Count} obras do contrato"), .. obras.Select(o => new Opcao(Chave(o.Id), o.Nome))]
            : [];
        Obra = OpcoesDeObra.FirstOrDefault(o => o.Chave == Chave(_obra)) ?? OpcoesDeObra.FirstOrDefault();
        _montando = false;
    }

    private void Montar()
    {
        TemContrato = _contrato is not null;
        SemContratos = !TemContrato;
        if (_contrato is not { } contrato)
        {
            return;
        }

        var analise = new AnaliseDaObra(_modelo!, contrato, _obra);
        var textos = new TextosDaObra(analise);
        Manchete = textos.Manchete;
        Indicadores = textos.Indicadores();
        TituloDasMedicoes = textos.TituloDasMedicoes;
        var colunas = analise.Colunas();
        _coluna = _coluna < colunas.Count ? _coluna : -1;
        Medicoes = textos.Medicoes(_coluna);
        DetalheDaColuna = _coluna < 0 ? null : TextosDaObra.Coluna(colunas[_coluna]);
        Identificacao = textos.Identificacao;
        Erp = textos.Erp;
        Aviso = textos.Aviso;
        TituloDoLado = textos.TituloDoLado;
        Etapas = Abertos.Manter(Etapas, textos.Etapas());
        _pendencias = textos.Pendencias();
        _recebimentos = textos.Recebimentos();
        MostrarListas();
        var meses = analise.Acumulado();
        _mes = _mes < meses.Count ? _mes : -1;
        TituloDoAcumulado = textos.TituloDoAcumulado;
        Acumulado = textos.Acumulado(_mes);
        DetalheDoMes = _mes < 0 ? null : textos.Mes(meses[_mes]);
    }

    private void MostrarListas()
    {
        Pendencias = [.. _todasAsPendencias ? _pendencias : _pendencias.Take(PendenciasNaTela)];
        HaMaisPendencias = _pendencias.Count > PendenciasNaTela;
        RotuloDasPendencias = _todasAsPendencias ? "Mostrar menos" : $"Ver todas as {_pendencias.Count} pendências";
        Recebimentos = [.. _todosOsRecebimentos ? _recebimentos : _recebimentos.Take(RecebimentosNaTela)];
        HaMaisRecebimentos = _recebimentos.Count > RecebimentosNaTela;
        RotuloDosRecebimentos = _todosOsRecebimentos ? "Mostrar menos" : $"Ver todos os {_recebimentos.Count} recebimentos";
    }
}
