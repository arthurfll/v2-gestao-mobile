using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Obras;

/// <summary>Lançamentos › Obras (docs/telas/obras.md).</summary>
public sealed partial class ObrasViewModel(PortasDeObras portas, Usuario usuario) : TelaViewModel
{
    private ApoioDeMedicoes? _apoio;

    public bool PodeEditar => _apoio?.PodeEditarObras ?? false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemObras))]
    public partial IReadOnlyList<LinhaDeObraCadastrada> Linhas { get; set; } = [];

    public bool SemObras => TemDados && Linhas.Count == 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemAvisoSemCentro))]
    public partial string? AvisoSemCentro { get; set; }

    public bool TemAvisoSemCentro => AvisoSemCentro is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormularioAberto))]
    public partial FormularioDeObraViewModel? Formulario { get; set; }

    public bool FormularioAberto => Formulario is not null;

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
        var resposta = await portas.Apoio.ObterApoioAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _apoio = resposta.Valor;
        TemDados = true;
        Linhas =
        [
            .. _apoio.Obras.Select(o => new LinhaDeObraCadastrada(
                o, _apoio.PodeEditarObras, new AsyncRelayCommand(() => AbrirAsync(o), () => _apoio.PodeEditarObras))),
        ];
        var sem = _apoio.Obras.Count(o => o.AtivaSemCentro);
        AvisoSemCentro = sem > 0 ? $"{sem} obra(s) ativa(s) sem centro de custo do ERP" : null;
        OnPropertyChanged(nameof(PodeEditar));
        OnPropertyChanged(nameof(SemObras));
        NovaCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(PodeEditar))]
    private Task NovaAsync() => AbrirAsync(null);

    private Task AbrirAsync(ObraCadastrada? obra)
    {
        Mensagem = null;
        var formulario = new FormularioDeObraViewModel(_apoio!, obra, portas, usuario, AoSalvarAsync, () => Formulario = null);
        Formulario = formulario;
        return formulario.CarregarCentrosAsync(CancellationToken.None);
    }

    private async Task AoSalvarAsync()
    {
        Formulario = null;
        await CarregarCommand.ExecuteAsync(null);
        Mensagem = "Obra salva.";
    }
}
