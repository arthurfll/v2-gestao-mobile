using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Presentation.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

/// <summary>Aditivos, centros de custo, cidades e histórico da ficha.</summary>
public sealed partial class FichaDoContratoViewModel
{
    private IReadOnlyList<CentroDeCusto>? _todos;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeAditivo> Aditivos { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<VinculoNaTela> Centros { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<VinculoNaTela> Cidades { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeEvento> Historico { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AditivoNumero), nameof(AditivoData), nameof(AditivoValor), nameof(AditivoDescricao))]
    public partial RascunhoDeAditivo Aditivo { get; set; } = new();

    [ObservableProperty]
    public partial string NovaCidade { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string BuscaDeCentro { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NadaEncontrado))]
    public partial IReadOnlyList<SugestaoDeCentro> Sugestoes { get; set; } = [];

    /// <summary>A busca de centros pedida por último; os testes esperam por ela.</summary>
    public Task Busca { get; private set; } = Task.CompletedTask;

    public bool NadaEncontrado => BuscaDeCentro.Length > 0 && _todos is not null && Sugestoes.Count == 0;

    public string TotalDosAditivos => Formato.Reais(Detalhe?.TotalDosAditivos ?? 0);

    public string ValorAtualizado => Formato.Reais(Detalhe?.ValorAtualizado ?? 0);

    public bool SemAditivos => Detalhe is { Aditivos.Count: 0 };

    public int QuantidadeDeCentros => Detalhe?.Centros.Count ?? 0;

    public bool SemCentros => Detalhe is { Centros.Count: 0 };

    public int QuantidadeDeCidades => Detalhe?.Cidades.Count ?? 0;

    public bool SemCidades => Detalhe is { Cidades.Count: 0 };

    public string AditivoNumero
    {
        get => Aditivo.Numero;
        set => Aditivo = Aditivo with { Numero = value ?? string.Empty };
    }

    public string AditivoData
    {
        get => Aditivo.Data;
        set => Aditivo = Aditivo with { Data = value ?? string.Empty };
    }

    public string AditivoValor
    {
        get => Aditivo.Valor;
        set => Aditivo = Aditivo with { Valor = value ?? string.Empty };
    }

    public string AditivoDescricao
    {
        get => Aditivo.Descricao;
        set => Aditivo = Aditivo with { Descricao = value ?? string.Empty };
    }

    partial void OnBuscaDeCentroChanged(string value) => Busca = SugerirAsync();

    private void MontarVinculos()
    {
        var d = Detalhe!;
        // Incluir segue normal; remover é remoção lógica e só o Super Admin pode.
        var remove = d.PodeEditar && _usuario.Superadmin;
        Aditivos = [.. d.Aditivos.Select(a => new LinhaDeAditivo(a, remove ? new AsyncRelayCommand(() => RemoverAditivoAsync(a.Id)) : null))];
        Centros =
        [
            .. d.Centros.Select(c => new VinculoNaTela(
                c.Nome, c, remove ? new AsyncRelayCommand(() => DefinirCentrosAsync(d.Centros.Where(x => x.Sk != c.Sk).Select(x => x.Sk))) : null)),
        ];
        Cidades =
        [
            .. d.Cidades.Select(c => new VinculoNaTela(
                c, null, remove ? new AsyncRelayCommand(() => DefinirCidadesAsync(d.Cidades.Where(x => x != c))) : null)),
        ];
        Historico = LinhaDeEvento.De(d.Historico);
        OnPropertyChanged(nameof(PodeVincular));
    }

    private async Task SugerirAsync()
    {
        if (BuscaDeCentro.Length > 0 && _todos is null)
        {
            var resposta = await _portas.Centros.ListarCentrosAsync(CancellationToken.None);
            if (!resposta.Sucesso)
            {
                Mensagem = "Falha ao carregar centros.";
                return;
            }

            _todos = resposta.Valor;
        }

        var vinculados = Detalhe?.Centros.Select(c => c.Sk).ToHashSet() ?? [];
        Sugestoes = BuscaDeCentro.Length == 0 || _todos is null ? [] :
        [
            .. SugestoesDeCentro.Para(BuscaDeCentro, _todos, vinculados).Select(c => new SugestaoDeCentro(
                c, new AsyncRelayCommand(() => VincularAsync(c.Sk), () => c.ContratoId is null or 0))),
        ];
        OnPropertyChanged(nameof(NadaEncontrado));
    }

    private Task VincularAsync(int sk)
    {
        BuscaDeCentro = string.Empty;
        return DefinirCentrosAsync(Detalhe!.Centros.Select(c => c.Sk).Append(sk));
    }

    private Task DefinirCentrosAsync(IEnumerable<int> pedidos)
    {
        var d = Detalhe!;
        var envio = Vinculos.ParaEnviar(d.Centros.Select(c => c.Sk), pedidos, _usuario.Superadmin);
        return TentarAsync(() => _portas.Vinculos.DefinirCentrosAsync(d.Id, envio, CancellationToken.None), () => _todos = null);
    }

    private Task DefinirCidadesAsync(IEnumerable<string> pedidas)
    {
        var d = Detalhe!;
        var envio = Vinculos.ParaEnviar(d.Cidades, pedidas, _usuario.Superadmin);
        return TentarAsync(() => _portas.Vinculos.DefinirCidadesAsync(d.Id, envio, CancellationToken.None));
    }

    [RelayCommand]
    private Task AdicionarCidadeAsync()
    {
        var nova = NovaCidade.Trim();
        if (nova.Length == 0 || Detalhe is null)
        {
            return Task.CompletedTask;
        }

        NovaCidade = string.Empty;
        return DefinirCidadesAsync(Detalhe.Cidades.Append(nova));
    }

    [RelayCommand]
    private Task IncluirAditivoAsync()
    {
        var (dados, erro) = Aditivo.ParaDados();
        if (dados is null)
        {
            Mensagem = erro;
            return Task.CompletedTask;
        }

        return TentarAsync(
            () => _portas.Aditivos.IncluirAsync(Detalhe!.Id, dados, CancellationToken.None), () => Aditivo = new());
    }

    private async Task RemoverAditivoAsync(int aditivo)
    {
        if (await _portas.Dialogos.ConfirmarAsync("Remover aditivo", "Remover este aditivo? (fica no histórico)", "Remover", "Cancelar"))
        {
            await TentarAsync(() => _portas.Aditivos.RemoverAsync(Detalhe!.Id, aditivo, CancellationToken.None));
        }
    }

    private async Task TentarAsync(Func<Task<Resultado<bool>>> gravar, Action? depois = null)
    {
        var resposta = await gravar();
        if (!resposta.Sucesso)
        {
            Mensagem = resposta.Falha!.Mensagem;
            return;
        }

        Mensagem = null;
        depois?.Invoke();
        await AtualizarAsync();
    }
}
