using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Application.Navegacao;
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
    private Area? _area;

    public PrincipalViewModel(
        SessaoAtual sessao, MontadorDeMenu montador, Sair sair, ILeitorDoPainelInicial painel, AvisoDeAmbiente aviso)
    {
        var usuario = sessao.Usuario ?? throw new InvalidOperationException("Sem sessão para montar o menu.");
        _areas = montador.Montar(usuario);

        Financeiro = Item("Financeiro", ChaveFinanceiro);
        Contratos = Item("Contratos", ChaveContratos);
        Compras = Item("Compras", ChaveCompras);
        Inicio = new ItemDaBarra("Início", ChaveInicio, true, new RelayCommand(IrParaInicio));
        Mais = new ItemDaBarra("Mais", "mais", true, new RelayCommand(AbrirMais));
        MenuMais = new MaisViewModel([.. _areas.Where(a => !NaBarra.Contains(a.Icone))], usuario, sair, Abrir);
        PainelInicial = new InicioViewModel(painel, usuario, aviso, AbrirRota);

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
    [NotifyPropertyChangedFor(nameof(MostrandoInicio), nameof(MostrandoEmConstrucao), nameof(MostrandoSubabas))]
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

    public bool MostrandoEmConstrucao => !MostrandoMais && !MostrandoInicio;

    // Área de uma página só não precisa de barra de cima.
    public bool MostrandoSubabas => !MostrandoMais && Subabas.Count > 1;

    // A home é o Início; quem não o tem cai na primeira área liberada, como na web.
    private Area? Home => _areas.FirstOrDefault(a => a.Icone == ChaveInicio) ?? _areas.FirstOrDefault();

    /// <summary>Botão voltar do aparelho: fora da home, volta a ela. Na home, deixa o sistema agir.</summary>
    public bool Voltar()
    {
        var naHome = Home is { } home ? !MostrandoMais && _area?.Icone == home.Icone : MostrandoMais;
        if (naHome)
        {
            return false;
        }

        IrParaInicio();
        return true;
    }

    private ItemDaBarra Item(string titulo, string chave)
    {
        var area = _areas.FirstOrDefault(a => a.Icone == chave);
        return new ItemDaBarra(titulo, chave, area is not null, new RelayCommand(() =>
        {
            if (area is not null)
            {
                Abrir(area);
            }
        }));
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
        Subabas = [.. area.Paginas.Select(p => new SubAba(p, area.Tipo, new RelayCommand(() => Selecionar(p))))];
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
    }

    private void AbrirMais()
    {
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
