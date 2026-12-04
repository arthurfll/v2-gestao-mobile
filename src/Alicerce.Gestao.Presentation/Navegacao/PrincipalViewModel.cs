using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Navegacao;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Inicio;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>
/// Navegação depois do login: barra inferior (Financeiro, Contratos, início, Compras, Mais) e, em cima, as
/// páginas da área aberta. Área sem lugar próprio na barra aparece em "Mais".
/// </summary>
public sealed partial class PrincipalViewModel : ObservableObject
{
    private const string ChaveInicio = "inicio";
    private const string ChaveFinanceiro = "financeiro";
    private const string ChaveContratos = "contratos";
    private const string ChaveCompras = "compras";

    private static readonly string[] NaBarra = [ChaveInicio, ChaveFinanceiro, ChaveContratos, ChaveCompras];

    private readonly IReadOnlyList<Area> _areas;
    private readonly Dictionary<string, Pagina> _ultimaPagina = new(StringComparer.Ordinal);
    private readonly Usuario _usuario;
    private readonly IDialogos _dialogos;
    private readonly Dictionary<string, IModuloDeTela> _modulos;
    private readonly Dictionary<string, TelaViewModel> _telas = new(StringComparer.Ordinal);
    private readonly RevalidacaoDeAcesso _revalidacao;
    private Area? _area;

    public PrincipalViewModel(
        SessaoAtual sessao, MontadorDeMenu montador, Sair sair, ILeitorDoPainelInicial painel, AvisoDeAmbiente aviso,
        IEnumerable<IModuloDeTela> modulos, IDialogos dialogos, RevalidacaoDeAcesso revalidacao)
    {
        var usuario = sessao.Usuario ?? throw new InvalidOperationException("Sem sessão para montar o menu.");
        _areas = montador.Montar(usuario);
        _usuario = usuario;
        _dialogos = dialogos;
        _modulos = modulos.ToDictionary(m => m.Rota, StringComparer.Ordinal);

        Financeiro = Item("Financeiro", ChaveFinanceiro);
        Contratos = Item("Contratos", ChaveContratos);
        Compras = Item("Compras", ChaveCompras);
        Inicio = new ItemDaBarra("Início", ChaveInicio, true, new AsyncRelayCommand(() => NavegarAsync(IrParaInicio)));
        Mais = new ItemDaBarra("Mais", "mais", true, new AsyncRelayCommand(() => NavegarAsync(AbrirMais)));
        MenuMais = new MaisViewModel(
            [.. _areas.Where(a => !NaBarra.Contains(a.Icone))], usuario, sair, area => _ = NavegarAsync(() => Abrir(area)));
        PainelInicial = new InicioViewModel(painel, usuario, aviso, rota => _ = NavegarAsync(() => AbrirRota(rota)));

        _revalidacao = revalidacao;
        revalidacao.HaDigitacaoPendente = () => Tela is { TemAlteracaoPendente: true };

        IrParaInicio();
    }

    public ItemDaBarra Financeiro { get; }

    public ItemDaBarra Contratos { get; }

    public ItemDaBarra Inicio { get; }

    public ItemDaBarra Compras { get; }

    public ItemDaBarra Mais { get; }

    public MaisViewModel MenuMais { get; }

    public InicioViewModel PainelInicial { get; }

    [ObservableProperty]
    public partial string Titulo { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(MostrandoInicio), nameof(MostrandoTela), nameof(MostrandoEmConstrucao), nameof(MostrandoSubabas))]
    public partial bool MostrandoMais { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrandoInicio), nameof(MostrandoEmConstrucao))]
    public partial Pagina? PaginaAtual { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrandoSubabas))]
    public partial IReadOnlyList<SubAba> Subabas { get; set; } = [];

    [ObservableProperty]
    public partial bool Lancamento { get; set; }

    [ObservableProperty]
    public partial bool Administracao { get; set; }

    public bool MostrandoInicio => !MostrandoMais && PaginaAtual?.Rota == ChaveInicio;

    /// <summary>Tela portada da página aberta; cada uma guarda filtros e digitação enquanto a sessão durar.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrandoTela), nameof(MostrandoEmConstrucao))]
    public partial TelaViewModel? Tela { get; set; }

    public bool MostrandoTela => !MostrandoMais && Tela is not null;

    public bool MostrandoEmConstrucao => !MostrandoMais && !MostrandoInicio && Tela is null;

    // Área de uma página só não precisa de barra de cima.
    public bool MostrandoSubabas => !MostrandoMais && Subabas.Count > 1;

    // A home é o Início; quem não o tem cai na primeira área liberada, como na web.
    private Area? Home => _areas.FirstOrDefault(a => a.Icone == ChaveInicio) ?? _areas.FirstOrDefault();

    /// <summary>Botão voltar do aparelho: fora da home, volta a ela. Na home, deixa o sistema agir.</summary>
    public bool Voltar()
    {
        if (MostrandoTela && Tela!.Voltar())
        {
            return true;
        }

        var naHome = Home is { } home ? !MostrandoMais && _area?.Icone == home.Icone : MostrandoMais;
        if (naHome)
        {
            return false;
        }

        _ = NavegarAsync(IrParaInicio);
        return true;
    }

    /// <summary>O app voltou ao primeiro plano: o acesso pode ter mudado no servidor.</summary>
    [RelayCommand]
    private Task RetomarAsync() => _revalidacao.ExecutarAsync();

    // Sair de um lançamento com digitação não gravada pede confirmação.
    private async Task NavegarAsync(Action ir)
    {
        if (Tela is { TemAlteracaoPendente: true } tela)
        {
            if (!await _dialogos.ConfirmarAsync(
                "Alterações não salvas", "Há alterações não salvas. Sair da tela mesmo assim?", "Sair", "Continuar editando"))
            {
                return;
            }

            tela.Descartar();
        }

        ir();
    }

    private ItemDaBarra Item(string titulo, string chave)
    {
        var area = _areas.FirstOrDefault(a => a.Icone == chave);
        return new ItemDaBarra(titulo, chave, area is not null, new AsyncRelayCommand(
            () => area is null ? Task.CompletedTask : NavegarAsync(() => Abrir(area))));
    }

    private void IrParaInicio()
    {
        if (Home is { } home)
        {
            Abrir(home);
        }
        else
        {
            AbrirMais();
        }
    }

    // Cada área reabre na página em que ficou.
    private void Abrir(Area area) => Abrir(area, _ultimaPagina.GetValueOrDefault(area.Icone) ?? area.Paginas[0]);

    private void AbrirRota(string rota)
    {
        foreach (var area in _areas)
        {
            if (area.Paginas.FirstOrDefault(p => p.Rota == rota) is { } pagina)
            {
                Abrir(area, pagina);
                return;
            }
        }
    }

    private void Abrir(Area area, Pagina pagina)
    {
        _area = area;
        MostrandoMais = false;
        Titulo = area.Nome;
        Lancamento = area.Tipo == TipoDeArea.Lancamento;
        Administracao = area.Tipo == TipoDeArea.Administracao;
        Subabas = [.. area.Paginas.Select(p => new SubAba(p, area.Tipo, new AsyncRelayCommand(
            () => p == PaginaAtual ? Task.CompletedTask : NavegarAsync(() => Selecionar(p)))))];
        Selecionar(pagina);
        Marcar(area.Icone);
    }

    private void Selecionar(Pagina pagina)
    {
        _ultimaPagina[_area!.Icone] = pagina;
        PaginaAtual = pagina;
        foreach (var aba in Subabas)
        {
            aba.Selecionada = aba.Pagina == pagina;
        }

        Tela = ObterTela(pagina.Rota);
        _ = Tela?.AtivarAsync();

        // Como as demais telas, o Início atualiza cada vez que passa a ser o visível.
        if (pagina.Rota == ChaveInicio)
        {
            _ = PainelInicial.AtivarAsync();
        }
    }

    private TelaViewModel? ObterTela(string rota)
    {
        if (_telas.TryGetValue(rota, out var tela))
        {
            return tela;
        }

        if (!_modulos.TryGetValue(rota, out var modulo))
        {
            return null;
        }

        return _telas[rota] = modulo.Criar(_usuario);
    }

    private void AbrirMais()
    {
        Tela = null;
        _area = null;
        MostrandoMais = true;
        Titulo = "Mais";
        Lancamento = Administracao = false;
        Subabas = [];
        PaginaAtual = null;
        Marcar(null);
    }

    private void Marcar(string? chave)
    {
        Inicio.Selecionado = chave == ChaveInicio;
        Financeiro.Selecionado = chave == ChaveFinanceiro;
        Contratos.Selecionado = chave == ChaveContratos;
        Compras.Selecionado = chave == ChaveCompras;
        Mais.Selecionado = chave is null || !NaBarra.Contains(chave);
    }
}
