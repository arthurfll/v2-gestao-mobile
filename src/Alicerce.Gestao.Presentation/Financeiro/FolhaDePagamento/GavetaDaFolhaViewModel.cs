using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;

/// <summary>Os lançamentos de um mês, com filtro próprio por tipo.</summary>
public sealed partial class GavetaDaFolhaViewModel : ObservableObject
{
    private RecorteDeLancamentos? _recorte;

    [ObservableProperty]
    public partial bool Aberta { get; set; }

    [ObservableProperty]
    public partial string Titulo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Resumo { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemTipos))]
    public partial IReadOnlyList<Opcao> Tipos { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Tipo { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeLancamento> Linhas { get; set; } = [];

    public bool TemTipos => Tipos.Count > 2;

    public void Abrir(RecorteDeLancamentos recorte)
    {
        _recorte = recorte;
        Tipos =
        [
            new(null, $"Todos os tipos ({recorte.Lancamentos.Count})"),
            .. recorte.Tipos.Select(t => new Opcao(
                t.Categoria, $"{Categorias.Nome(t.Categoria)} · {Moeda.Compacto(t.Valor)} ({t.Quantidade})")),
        ];
        Tipo = Tipos[0];
        Listar();
        Aberta = true;
    }

    partial void OnTipoChanged(Opcao? value)
    {
        if (value is not null)
        {
            Listar();
        }
    }

    private void Listar()
    {
        if (_recorte is null)
        {
            return;
        }

        var tipo = Tipo?.Chave;
        var lancamentos = _recorte.Lancamentos.Where(l => tipo is null || l.Categoria == tipo).ToList();
        Titulo = _recorte.Titulo + (tipo is null ? string.Empty : " · " + Categorias.Nome(tipo));
        Resumo = $"{lancamentos.Count} lançamentos · {Texto.Reais(lancamentos.Sum(l => l.Valor))} · maiores primeiro"
            + " · encargos aparecem onde foram lançados (sem o rateio da Matriz)";
        Linhas = [.. lancamentos.Select(l => new LinhaDeLancamento(
            $"{Formato.Data(l.Data)} · {Categorias.Nome(l.Categoria)}",
            l.Fornecedor, Texto.Reais(l.Valor), l.Historico, $"{l.Centro} · {l.Erp}"))];
    }

    [RelayCommand]
    private void Fechar() => Aberta = false;
}
