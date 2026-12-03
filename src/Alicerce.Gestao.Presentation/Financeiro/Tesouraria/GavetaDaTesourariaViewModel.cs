using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>O que abre por cima da tela: a memória de cálculo ou as premissas ("Como ler").</summary>
public sealed partial class GavetaDaTesourariaViewModel(Func<MemoriaDaTesouraria?> memoria, Func<string> premissas) : ObservableObject
{
    private static readonly (AbaDaMemoria Aba, string Nome)[] NomesDasAbas =
    [
        (AbaDaMemoria.Semana, "Pior semana"), (AbaDaMemoria.Hoje, "Hoje"), (AbaDaMemoria.AReceber, "A receber"),
        (AbaDaMemoria.ContasLancadas, "Contas lançadas"), (AbaDaMemoria.Atrasados, "Atrasados"),
        (AbaDaMemoria.NaoLancado, "Não lançado"), (AbaDaMemoria.NovasMedicoes, "Novas medições"), (AbaDaMemoria.Fim, "Fim"),
        (AbaDaMemoria.Cenarios, "Cenários"),
    ];

    private AbaDaMemoria _aba;
    private int _semana = -1;
    private bool _mostrandoPremissas;

    [ObservableProperty]
    public partial bool Aberta { get; set; }

    [ObservableProperty]
    public partial string Titulo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Subtitulo { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemAbas))]
    public partial IReadOnlyList<Ficha> Abas { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<ItemDaMemoria> Itens { get; set; } = [];

    public bool TemAbas => Abas.Count > 0;

    public void Abrir(AbaDaMemoria aba, int semana = -1)
    {
        (_aba, _semana, _mostrandoPremissas) = (aba, semana, false);
        Montar();
        Aberta = true;
    }

    public void AbrirPremissas(IReadOnlyList<(string Titulo, string Texto)> paragrafos)
    {
        _mostrandoPremissas = true;
        Titulo = "Premissas da Tesouraria";
        Subtitulo = string.Empty;
        Abas = [];
        Itens = [.. paragrafos.SelectMany(p => new ItemDaMemoria[] { new TituloNaMemoria(p.Titulo), new NotaNaMemoria(p.Texto, false) })];
        Aberta = true;
    }

    /// <summary>Refaz a conta aberta quando os dados mudam.</summary>
    public void Atualizar()
    {
        if (Aberta && !_mostrandoPremissas)
        {
            Montar();
        }
    }

    private void Montar()
    {
        if (memoria() is not { } conta)
        {
            return;
        }

        Titulo = "Como chegou neste número";
        Subtitulo = premissas();
        Abas = [.. NomesDasAbas.Select(a => new Ficha(
            a.Aba == AbaDaMemoria.Semana && _semana >= 0 ? $"Semana {_semana + 1}" : a.Nome,
            a.Aba == _aba,
            new RelayCommand(() => Abrir(a.Aba))))];
        Itens = [.. conta.Montar(_aba, _semana).SelectMany(Achatar)];
    }

    private static IEnumerable<ItemDaMemoria> Achatar(BlocoDaMemoria bloco) => bloco switch
    {
        TituloDeBloco t => [new TituloNaMemoria(t.Texto)],
        ContaDeBloco c => [new ContaNaMemoria(c.Linhas)],
        NotaDeBloco n => [new NotaNaMemoria(n.Texto, n.Tipo == TipoDeNota.Aviso)],
        TabelaDeBloco t => Registros(t),
        _ => [],
    };

    private static IEnumerable<ItemDaMemoria> Registros(TabelaDeBloco tabela)
    {
        RegistroNaMemoria Registro(IReadOnlyList<string> celulas, bool destaque, bool total) => new(
            total ? $"{celulas[0]} {celulas[1]}".Trim() : celulas[tabela.ColunaDoNome],
            celulas[tabela.ColunaDoValor],
            string.Join(" · ", celulas
                .Select((c, i) => (Celula: c, Indice: i))
                .Where(x => x.Indice != tabela.ColunaDoValor && x.Celula.Length > 0
                    && (total ? x.Indice > 1 : x.Indice != tabela.ColunaDoNome))
                .Select(x => $"{tabela.Cabecalho[x.Indice]}: {x.Celula.Replace('\n', ' ')}")),
            destaque, total);

        var linhas = tabela.Linhas.Select((l, i) => (ItemDaMemoria)Registro(l, i == tabela.Destaque, false));
        return tabela.Total is { } t ? linhas.Append(Registro(t, false, true)) : linhas;
    }

    [RelayCommand]
    private void Fechar() => Aberta = false;
}
