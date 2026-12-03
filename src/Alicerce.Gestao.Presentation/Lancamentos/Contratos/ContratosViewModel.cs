using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

/// <summary>Lançamentos › Contratos (docs/telas/contratos.md).</summary>
public sealed partial class ContratosViewModel : TelaViewModel
{
    private const string Todos = "TODOS";

    private readonly PortasDeContratos _portas;
    private readonly Usuario _usuario;
    private ListaDeContratos? _lista;
    private FiltroDeContratos _filtro = new();

    public ContratosViewModel(PortasDeContratos portas, Usuario usuario)
    {
        (_portas, _usuario) = (portas, usuario);
        Filtros = [Escolha(SituacaoDoContrato.Ativa), Escolha(SituacaoDoContrato.Suspensa), Escolha(SituacaoDoContrato.Finalizada), Escolha(null)];
        Contar();
    }

    public IReadOnlyList<EscolhaViewModel> Filtros { get; }

    public bool PodeEditar => _lista?.PodeEditar ?? false;

    [ObservableProperty]
    public partial string Busca { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Ativos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ValorDosAtivos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AditivosDosAtivos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SobreOOriginal { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SemCentro { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemContratos))]
    public partial IReadOnlyList<LinhaDeContrato> Linhas { get; set; } = [];

    public bool SemContratos => TemDados && Linhas.Count == 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FichaAberta))]
    public partial FichaDoContratoViewModel? Ficha { get; set; }

    public bool FichaAberta => Ficha is not null;

    public override bool TemAlteracaoPendente => Ficha?.TemAlteracao ?? false;

    public override void Descartar() => Ficha = null;

    public override bool Voltar()
    {
        if (Ficha is not { } ficha)
        {
            return false;
        }

        ficha.FecharCommand.Execute(null);
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await _portas.Leitor.ListarAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _lista = resposta.Valor;
        TemDados = true;
        var indicadores = IndicadoresDeContratos.De(_lista.Contratos);
        Ativos = indicadores.Ativos.ToString(System.Globalization.CultureInfo.InvariantCulture);
        ValorDosAtivos = Formato.Reais(indicadores.ValorAtualizado);
        AditivosDosAtivos = Formato.Reais(indicadores.Aditivos);
        SobreOOriginal = indicadores.SobreOOriginal;
        SemCentro = indicadores.SemCentro.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Contar();
        Filtrar();
        OnPropertyChanged(nameof(PodeEditar));
        NovoCommand.NotifyCanExecuteChanged();
    }

    partial void OnBuscaChanged(string value)
    {
        _filtro = _filtro with { Busca = value ?? string.Empty };
        Filtrar();
    }

    private static string Chave(SituacaoDoContrato? situacao) => situacao?.ToString() ?? Todos;

    private EscolhaViewModel Escolha(SituacaoDoContrato? situacao) => new(Chave(situacao), new RelayCommand(() =>
    {
        _filtro = _filtro with { Situacao = situacao };
        Contar();
        Filtrar();
    }));

    private void Contar()
    {
        var contratos = _lista?.Contratos ?? [];
        foreach (var filtro in Filtros)
        {
            SituacaoDoContrato? situacao = filtro.Chave == Todos ? null : Enum.Parse<SituacaoDoContrato>(filtro.Chave);
            var rotulo = situacao is { } s ? TextosDeContrato.Situacao(s) : "Todos";
            filtro.Rotulo = $"{rotulo} ({contratos.Count(k => situacao is null || k.Situacao == situacao)})";
            filtro.Marcada = filtro.Chave == Chave(_filtro.Situacao);
        }
    }

    private void Filtrar()
    {
        if (_lista is not null)
        {
            Linhas = [.. _filtro.Aplicar(_lista.Contratos).Select(k => new LinhaDeContrato(k, new RelayCommand(() => Abrir(k.Id))))];
            OnPropertyChanged(nameof(SemContratos));
        }
    }

    [RelayCommand(CanExecute = nameof(PodeEditar))]
    private void Novo() => Abrir(null);

    private void Abrir(int? id)
    {
        Mensagem = null;
        var ficha = new FichaDoContratoViewModel(id, _portas, _usuario, () => CarregarCommand.ExecuteAsync(null), () => Ficha = null);
        Ficha = ficha;
        _ = ficha.AtivarAsync();
    }
}
