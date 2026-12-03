using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>A barra de filtros da Agenda. O estado é o da Agenda; aqui ficam as listas e o que se digita.</summary>
public sealed partial class FiltrosDaAgendaViewModel(
    Func<EstadoDaAgenda> estado, Action<Func<EstadoDaAgenda, EstadoDaAgenda>> mudar) : ObservableObject
{
    private bool _montando;

    [ObservableProperty]
    public partial bool Abertos { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeErp { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Erp { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeObra { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Obra { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeGrupo { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Grupo { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeSubgrupo { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Subgrupo { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeCredor { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Credor { get; set; }

    public IReadOnlyList<Opcao> OpcoesDePrioridade { get; } =
        [new(null, "Prioridade: todas"), .. Prioridades.Todas.Select(p => new Opcao(p.Chave, p.Nome))];

    [ObservableProperty]
    public partial Opcao? Prioridade { get; set; }

    public IReadOnlyList<Opcao> OpcoesDeValor { get; } =
        [new(null, "Valor do título: todos"), .. FaixasDeValor.Todas.Select(f => new Opcao(f.Chave, f.Rotulo))];

    [ObservableProperty]
    public partial Opcao? Valor { get; set; }

    [ObservableProperty]
    public partial bool FaixaLivre { get; set; }

    [ObservableProperty]
    public partial string Minimo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Maximo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Busca { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Ligados { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool TemLigados { get; set; }

    [ObservableProperty]
    public partial string Botao { get; set; } = "Filtros";

    /// <summary>Refaz as listas a partir dos dados e mostra o que está escolhido.</summary>
    public void Sincronizar(ModeloDasContasAPagar modelo, IReadOnlyList<string> ligados)
    {
        var atual = estado();
        var f = atual.Filtros;
        _montando = true;
        (OpcoesDeErp, Erp) = Montar(
            OpcoesDeErp, "ERP: os dois", [new(Erps.G90, "G90"), new(Erps.Informakon, "Informakon")], f.Erp);
        (OpcoesDeObra, Obra) = Montar(OpcoesDeObra, "Obra: todas", Unicos(modelo.Titulos, x => x.Titulo.Obra), f.Obra);
        (OpcoesDeGrupo, Grupo) = Montar(
            OpcoesDeGrupo, "Grupo: todos", Unicos(modelo.Titulos, x => GruposDeTitulo.Nome(x.Titulo.Grupo)), f.Grupo);
        (OpcoesDeSubgrupo, Subgrupo) = Montar(
            OpcoesDeSubgrupo, "Subgrupo: todos",
            Unicos(modelo.Titulos.Where(x => f.Grupo is null || GruposDeTitulo.Nome(x.Titulo.Grupo) == f.Grupo), x => x.Titulo.Subgrupo),
            f.Subgrupo);
        (OpcoesDeCredor, Credor) = Montar(
            OpcoesDeCredor, "Credor: todos",
            [
                .. modelo.Titulos.Select(x => x.Credor).Distinct(StringComparer.Ordinal)
                    .Select(k => new Opcao(k, modelo.NomeDoCredor(k)))
                    .OrderBy(o => o.Rotulo, Alfabetica),
            ],
            f.Credor);
        Prioridade = OpcoesDePrioridade.First(o => o.Chave == f.Prioridade);
        Valor = OpcoesDeValor.First(o => o.Chave == atual.FaixaDeValor);
        FaixaLivre = atual.FaixaDeValor == FaixasDeValor.Livre;
        Busca = f.Busca;
        Ligados = string.Join(" · ", ligados);
        TemLigados = ligados.Count > 0;
        Botao = ligados.Count > 0 ? $"Filtros ({ligados.Count})" : "Filtros";
        _montando = false;
    }

    private static StringComparer Alfabetica { get; } =
        StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), false);

    private static List<Opcao> Unicos(IEnumerable<TituloClassificado> titulos, Func<TituloClassificado, string> campo) =>
    [
        .. titulos.Select(campo).Where(v => v.Length > 0).Distinct(StringComparer.Ordinal)
            .Order(Alfabetica).Select(v => new Opcao(v, v)),
    ];

    // Filtro cujo valor saiu dos dados continua na lista: nunca troca em silêncio. Lista igual é reaproveitada,
    // para a escolha não piscar a cada filtro.
    private static (IReadOnlyList<Opcao>, Opcao) Montar(
        IReadOnlyList<Opcao> anteriores, string todos, IReadOnlyList<Opcao> valores, string? atual)
    {
        List<Opcao> novas = [new(null, todos)];
        if (atual is not null && valores.All(v => v.Chave != atual))
        {
            novas.Add(new(atual, atual + " (fora dos dados)"));
        }

        novas.AddRange(valores);
        var lista = anteriores.SequenceEqual(novas) ? anteriores : novas;
        return (lista, lista.First(o => o.Chave == atual));
    }

    partial void OnErpChanged(Opcao? value) => Escolher(value, (f, v) => f with { Erp = v });

    partial void OnObraChanged(Opcao? value) => Escolher(value, (f, v) => f with { Obra = v });

    partial void OnGrupoChanged(Opcao? value) => Escolher(value, (f, v) => f.Grupo == v ? f : f with { Grupo = v, Subgrupo = null });

    partial void OnSubgrupoChanged(Opcao? value) => Escolher(value, (f, v) => f with { Subgrupo = v });

    partial void OnCredorChanged(Opcao? value) => Escolher(value, (f, v) => f with { Credor = v });

    partial void OnPrioridadeChanged(Opcao? value) => Escolher(value, (f, v) => f with { Prioridade = v });

    partial void OnValorChanged(Opcao? value)
    {
        if (_montando || value is null || value.Chave == estado().FaixaDeValor)
        {
            return;
        }

        if (value.Chave == FaixasDeValor.Livre)
        {
            // Os limites passam a vir dos campos livres, começando pelos atuais.
            var f = estado().Filtros;
            Digitar(f.Minimo, f.Maximo);
            mudar(e => e with { FaixaDeValor = value.Chave });
            return;
        }

        var faixa = FaixasDeValor.Todas.FirstOrDefault(x => x.Chave == value.Chave);
        mudar(e => e with
        {
            FaixaDeValor = value.Chave,
            Filtros = e.Filtros with { Minimo = faixa?.Minimo, Maximo = faixa?.Maximo },
            Dia = null,
        });
    }

    partial void OnMinimoChanged(string value) => LerValores();

    partial void OnMaximoChanged(string value) => LerValores();

    partial void OnBuscaChanged(string value)
    {
        if (!_montando && value != estado().Filtros.Busca)
        {
            mudar(e => e with { Filtros = e.Filtros with { Busca = value ?? string.Empty } });
        }
    }

    [RelayCommand]
    private void Abrir() => Abertos = true;

    [RelayCommand]
    private void Fechar() => Abertos = false;

    [RelayCommand]
    private void Limpar()
    {
        Digitar(null, null);
        mudar(e => e with { Filtros = new(), FaixaDeValor = null, Dia = null });
    }

    private void Digitar(decimal? minimo, decimal? maximo)
    {
        var montando = _montando;
        _montando = true;
        Minimo = minimo?.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) ?? string.Empty;
        Maximo = maximo?.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) ?? string.Empty;
        _montando = montando;
    }

    private void LerValores()
    {
        if (_montando)
        {
            return;
        }

        mudar(e => e with
        {
            FaixaDeValor = FaixasDeValor.Livre,
            Filtros = e.Filtros with { Minimo = FaixasDeValor.Ler(Minimo), Maximo = FaixasDeValor.Ler(Maximo) },
            Dia = null,
        });
    }

    // A lista de escolha anula a seleção enquanto troca as opções: isso não é um filtro.
    private void Escolher(Opcao? escolhida, Func<FiltrosDaAgenda, string?, FiltrosDaAgenda> aplicar)
    {
        if (_montando || escolhida is null)
        {
            return;
        }

        var filtros = estado().Filtros;
        var novos = aplicar(filtros, escolhida.Chave);
        if (novos != filtros)
        {
            mudar(e => e with { Filtros = novos, Dia = null });
        }
    }
}
