using System.Globalization;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <summary>Lançamentos › Medições (docs/telas/medicoes.md).</summary>
public sealed partial class MedicoesViewModel : TelaViewModel
{
    private const string AbaDeMedicoes = "medicoes";
    private const string AbaDeConferencia = "conferencia";

    private readonly PortasDeMedicoes _portas;
    private readonly Usuario _usuario;
    private ApoioDeMedicoes? _apoio;
    private ListaDeMedicoes? _lista;
    private FiltroDeMedicoes _filtro = new();
    private bool _montando;

    public MedicoesViewModel(PortasDeMedicoes portas, Usuario usuario)
    {
        (_portas, _usuario) = (portas, usuario);
        Abas = [Escolha(AbaDeMedicoes, "Medições", () => MostrarAbaAsync(false)), Escolha(AbaDeConferencia, "Conferência da migração", () => MostrarAbaAsync(true))];
        Situacoes =
        [
            Situacao(SituacaoDasMedicoes.AReceber, "A receber"), Situacao(SituacaoDasMedicoes.Recebidas, "Recebidas"),
            Situacao(SituacaoDasMedicoes.Todas, "Todas"),
        ];
        Marcar();
    }

    public IReadOnlyList<EscolhaViewModel> Abas { get; }

    public IReadOnlyList<EscolhaViewModel> Situacoes { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaLista))]
    public partial bool NaConferencia { get; set; }

    public bool NaLista => !NaConferencia;

    public bool PodeConferir => _apoio?.PodeConferir ?? false;

    public bool PodeEditar => _apoio?.PodeEditar ?? false;

    [ObservableProperty]
    public partial string AReceber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string QuantidadeAReceber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Ate30 { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Ate60 { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Reajustes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Contratos { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Contrato { get; set; }

    [ObservableProperty]
    public partial string Busca { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemMedicoes))]
    public partial IReadOnlyList<LinhaDeMedicao> Linhas { get; set; } = [];

    public bool SemMedicoes => TemDados && Linhas.Count == 0;

    [ObservableProperty]
    public partial bool MostrandoRobo { get; set; }

    [ObservableProperty]
    public partial bool MostrandoNotas { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<ItemDoRobo> ObrasDoRobo { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<ItemDoRobo> ObrasSemCadastro { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<ItemDoRobo> Composicoes { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<NotaPendente> Notas { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ItensConferidos))]
    public partial IReadOnlyList<ItemConferidoViewModel> Conferencia { get; set; } = [];

    public bool ItensConferidos => Conferencia.Count > 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormularioAberto))]
    public partial FormularioDeMedicaoViewModel? Formulario { get; set; }

    public bool FormularioAberto => Formulario is not null;

    public int TotalDoRobo => _lista?.Robo.Total ?? 0;

    public bool TemRobo => TotalDoRobo > 0;

    public string TituloDoRobo => $"Cadastros do robô a conferir ({TotalDoRobo})";

    public bool TemObrasDoRobo => ObrasDoRobo.Count > 0;

    public bool TemObrasSemCadastro => ObrasSemCadastro.Count > 0;

    public bool TemComposicoes => Composicoes.Count > 0;

    public bool TemNotas => Notas.Count > 0;

    public string TituloDasNotas => $"Notas do ERP sem medição no site ({Notas.Count})";

    public override bool TemAlteracaoPendente => Formulario?.Sujo ?? false;

    public override void Descartar() => Formulario = null;

    public override bool Voltar()
    {
        if (Formulario is not { } formulario)
        {
            return false;
        }

        formulario.FecharCommand.Execute(null);
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var apoio = await _portas.Apoio.ObterApoioAsync(cancelamento);
        if (!Aceitar(apoio))
        {
            return;
        }

        var lista = await _portas.Leitor.ListarAsync(cancelamento);
        if (!Aceitar(lista))
        {
            return;
        }

        (_apoio, _lista) = (apoio.Valor, lista.Valor);
        TemDados = true;
        Montar();
        if (NaConferencia)
        {
            await CarregarConferenciaAsync(cancelamento);
        }
    }

    partial void OnContratoChanged(Opcao? value)
    {
        if (!_montando && value is not null)
        {
            _filtro = _filtro with { ContratoId = value.Chave is null ? null : int.Parse(value.Chave, CultureInfo.InvariantCulture) };
            Filtrar();
        }
    }

    partial void OnBuscaChanged(string value)
    {
        _filtro = _filtro with { Busca = value ?? string.Empty };
        Filtrar();
    }

    private static EscolhaViewModel Escolha(string chave, string rotulo, Func<Task> escolher) =>
        new(chave, new AsyncRelayCommand(escolher)) { Rotulo = rotulo };

    private EscolhaViewModel Situacao(SituacaoDasMedicoes situacao, string rotulo) => Escolha(situacao.ToString(), rotulo, () =>
    {
        _filtro = _filtro with { Situacao = situacao };
        Marcar();
        Filtrar();
        return Task.CompletedTask;
    });

    private void Marcar()
    {
        foreach (var situacao in Situacoes)
        {
            situacao.Marcada = situacao.Chave == _filtro.Situacao.ToString();
        }

        foreach (var aba in Abas)
        {
            aba.Marcada = (aba.Chave == AbaDeConferencia) == NaConferencia;
        }
    }

    private async Task MostrarAbaAsync(bool conferencia)
    {
        NaConferencia = conferencia && PodeConferir;
        Marcar();
        Mensagem = null;
        if (NaConferencia)
        {
            await CarregarConferenciaAsync(CancellationToken.None);
        }
    }

    private void Montar()
    {
        var (apoio, lista) = (_apoio!, _lista!);
        var resumo = ResumoAReceber.De(lista.Medicoes);
        AReceber = Formato.Reais(resumo.SemReajustes);
        QuantidadeAReceber = $"{resumo.QuantidadeSemReajustes} medições";
        Ate30 = Formato.Reais(resumo.Ate30);
        Ate60 = Formato.Reais(resumo.Ate60);
        Reajustes = Formato.Reais(resumo.Reajustes);
        Abas[1].Rotulo = "Conferência da migração" + (lista.ConferenciaPendente > 0 ? $" ({lista.ConferenciaPendente})" : string.Empty);

        _montando = true;
        Contratos =
        [
            new(null, "Todos os contratos"),
            .. apoio.Contratos.Where(k => lista.Medicoes.Any(m => m.ContratoId == k.Id))
                .Select(k => new Opcao(k.Id.ToString(CultureInfo.InvariantCulture), k.Nome)),
        ];
        Contrato = Contratos.FirstOrDefault(c => c.Chave == _filtro.ContratoId?.ToString(CultureInfo.InvariantCulture)) ?? Contratos[0];
        _montando = false;
        _filtro = _filtro with { ContratoId = Contrato.Chave is null ? null : _filtro.ContratoId };

        MontarRobo(lista.Robo, apoio);
        Notas =
        [
            .. lista.NotasSemMedicao.Select(n => new NotaPendente(
                n, apoio.PodeEditar, new RelayCommand(() => Abrir(null, RascunhoDeMedicao.DaNota(n)), () => n.ContratoId is > 0))),
        ];
        Filtrar();
        OnPropertyChanged(nameof(PodeConferir));
        OnPropertyChanged(nameof(PodeEditar));
        OnPropertyChanged(nameof(TemNotas));
        OnPropertyChanged(nameof(TituloDasNotas));
        NovaCommand.NotifyCanExecuteChanged();
    }

    private void MontarRobo(QuadroDoRobo robo, ApoioDeMedicoes apoio)
    {
        ObrasDoRobo = [.. robo.Obras.Select(o => new ItemDoRobo(o.Nome, $"{o.Codigo} · {o.Contrato} · {o.Conferir}"))];
        var podeIgnorar = apoio.PodeEditarObras && _usuario.Superadmin;
        ObrasSemCadastro =
        [
            .. robo.SemCadastro.Select(o => new ItemDoRobo(
                o.Codigo,
                $"{(o.Orgao == "RODOVIAS" ? "Rodovias" : "Edificações")} · {o.Medicoes.Count} BM(s), última "
                    + $"{o.Medicoes.Select(m => m.Periodo).Order(StringComparer.Ordinal).LastOrDefault() ?? "—"} · {o.Descricao}",
                podeIgnorar ? new AsyncRelayCommand(() => IgnorarAsync(o.Codigo)) : null,
                "ignorar")),
        ];
        Composicoes =
        [
            .. robo.Composicao.Select(m => new ItemDoRobo(
                m.Obra, $"BM {m.Bm} · {TextosDeMedicao.Competencia(m.Competencia)} · {Formato.Reais(m.Valor)}",
                new RelayCommand(() => Abrir(m.Id, null)), "abrir")),
        ];
        OnPropertyChanged(nameof(TotalDoRobo));
        OnPropertyChanged(nameof(TemRobo));
        OnPropertyChanged(nameof(TituloDoRobo));
        OnPropertyChanged(nameof(TemObrasDoRobo));
        OnPropertyChanged(nameof(TemObrasSemCadastro));
        OnPropertyChanged(nameof(TemComposicoes));
    }

    private void Filtrar()
    {
        if (_lista is not null)
        {
            Linhas = [.. _filtro.Aplicar(_lista.Medicoes).Select(m => new LinhaDeMedicao(m, new RelayCommand(() => Abrir(m.Id, null))))];
            OnPropertyChanged(nameof(SemMedicoes));
        }
    }

    private void Abrir(int? id, RascunhoDeMedicao? inicial)
    {
        Mensagem = null;
        var formulario = new FormularioDeMedicaoViewModel(_apoio!, id, inicial, _portas, AoSalvarAsync, () => Formulario = null);
        Formulario = formulario;
        _ = formulario.AtivarAsync();
    }

    private async Task AoSalvarAsync(string mensagem)
    {
        Formulario = null;
        await CarregarCommand.ExecuteAsync(null);
        Mensagem = mensagem;
    }

    [RelayCommand(CanExecute = nameof(PodeEditar))]
    private void Nova() => Abrir(null, null);

    [RelayCommand]
    private void AlternarRobo() => MostrandoRobo = !MostrandoRobo;

    [RelayCommand]
    private void AlternarNotas() => MostrandoNotas = !MostrandoNotas;

    private async Task IgnorarAsync(string codigo)
    {
        var resposta = await _portas.Ignorador.IgnorarAsync(codigo, CancellationToken.None);
        if (resposta.Sucesso)
        {
            await CarregarCommand.ExecuteAsync(null);
        }
        else
        {
            Mensagem = resposta.Falha!.Mensagem;
        }
    }

    private async Task CarregarConferenciaAsync(CancellationToken cancelamento)
    {
        var resposta = await _portas.Conferencia.ListarAsync(cancelamento);
        if (resposta.Sucesso)
        {
            Conferencia = [.. resposta.Valor.Select(i => new ItemConferidoViewModel(i, _usuario.Superadmin, DecidirAsync))];
        }
        else
        {
            Mensagem = resposta.Falha!.Mensagem;
        }
    }

    private async Task DecidirAsync(ItemDaConferencia item, DecisaoDaConferencia decisao)
    {
        if (!_usuario.Superadmin && RegrasDaConferencia.ExigeSuperadmin(decisao))
        {
            Mensagem = "Só o Super Admin pode desconsiderar/zerar uma medição na conferência.";
            return;
        }

        Mensagem = null;
        var resposta = await _portas.Conferencia.DecidirAsync(item.Id, decisao, CancellationToken.None);
        if (resposta.Sucesso)
        {
            // A lista de medições muda junto; a recarga traz também a conferência.
            await CarregarCommand.ExecuteAsync(null);
        }
        else
        {
            Mensagem = resposta.Falha!.Mensagem;
        }
    }
}
