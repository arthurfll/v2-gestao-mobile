using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Obra, tipo, grupo e beneficiário.</summary>
public sealed partial class FiltrosDoFluxoViewModel(
    Func<EstadoDoFluxo> estado, Action<Func<EstadoDoFluxo, EstadoDoFluxo>> mudar, Action<string> abrirFicha) : ObservableObject
{
    private const int AchadosNaTela = 20;

    private static readonly StringComparer Alfabetica =
        StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), false);

    private ModeloDoFluxo? _modelo;
    private bool _montando;

    [ObservableProperty]
    public partial bool Abertos { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeObra { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Obra { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeTipo { get; set; } =
        [new(null, "Tipo de despesa: todos"), .. TiposDeDespesa.Todos.Select(t => new Opcao(t.Chave, t.Nome))];

    [ObservableProperty]
    public partial Opcao? Tipo { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeGrupo { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Grupo { get; set; }

    [ObservableProperty]
    public partial string Busca { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemAchados))]
    public partial IReadOnlyList<Escolha> Achados { get; set; } = [];

    public bool TemAchados => Achados.Count > 0;

    public void Sincronizar(ModeloDoFluxo modelo)
    {
        _modelo = modelo;
        var atual = estado();
        _montando = true;
        var dados = modelo.Dados;
        var obras = dados.Saidas.Select(s => s.Obra).Concat(dados.Entradas.Select(e => e.Centro))
            .Where(o => o.Length > 0).Distinct(StringComparer.Ordinal).Order(Alfabetica);
        (OpcoesDeObra, Obra) = Montar(
            OpcoesDeObra,
            [
                new(null, "Obra: todas"), new(Obras.SoObras, "▸ só obras"),
                new(Obras.SoEstrutura, "▸ só estrutura (escritório, matriz, equip.)"), .. obras.Select(o => new Opcao(o, o)),
            ],
            atual.Obra);
        Tipo = OpcoesDeTipo.First(o => o.Chave == atual.Tipo);
        (OpcoesDeGrupo, Grupo) = Montar(
            OpcoesDeGrupo,
            [new(null, "Grupo: todos"), .. dados.Saidas.Select(s => s.Grupo).Distinct(StringComparer.Ordinal).Order(Alfabetica).Select(g => new Opcao(g, g))],
            atual.Grupo);
        _montando = false;
    }

    // Filtro cujo valor saiu dos dados continua na lista: nunca troca em silêncio.
    private static (IReadOnlyList<Opcao>, Opcao) Montar(IReadOnlyList<Opcao> anteriores, List<Opcao> novas, string? atual)
    {
        if (atual is not null && novas.All(o => o.Chave != atual))
        {
            novas.Add(new(atual, atual + " (fora dos dados)"));
        }

        var lista = anteriores.SequenceEqual(novas) ? anteriores : novas;
        return (lista, lista.First(o => o.Chave == atual));
    }

    partial void OnObraChanged(Opcao? value) => Escolher(value, estado().Obra, v => e => e with { Obra = v });

    partial void OnTipoChanged(Opcao? value) => Escolher(value, estado().Tipo, v => e => e with { Tipo = v });

    partial void OnGrupoChanged(Opcao? value) => Escolher(value, estado().Grupo, v => e => e with { Grupo = v });

    partial void OnBuscaChanged(string value) => Achados = _modelo is null
        ? []
        :
        [
            .. _modelo.Procurar(value ?? string.Empty).Take(AchadosNaTela)
                .Select(k => new Escolha(_modelo.Nome(k), false, new RelayCommand(() => Escolher(k)))),
        ];

    [RelayCommand]
    private void Abrir() => Abertos = true;

    [RelayCommand]
    private void Fechar() => Abertos = false;

    [RelayCommand]
    private void Limpar()
    {
        Busca = string.Empty;
        mudar(e => e with { Obra = null, Tipo = null, Grupo = null, Beneficiario = null });
    }

    // Como na web: escolher pela busca filtra a tela e abre a ficha.
    private void Escolher(string beneficiario)
    {
        Busca = string.Empty;
        Abertos = false;
        mudar(e => e with { Beneficiario = beneficiario });
        abrirFicha(beneficiario);
    }

    // A lista de escolha anula a seleção enquanto troca as opções: isso não é um filtro.
    private void Escolher(Opcao? escolhida, string? atual, Func<string?, Func<EstadoDoFluxo, EstadoDoFluxo>> aplicar)
    {
        if (!_montando && escolhida is not null && escolhida.Chave != atual)
        {
            mudar(aplicar(escolhida.Chave));
        }
    }
}
