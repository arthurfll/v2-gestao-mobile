using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Relatorio;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Contratos.Relatorio;

/// <summary>O rascunho dos filtros: só vale depois de "Aplicar filtros".</summary>
public sealed partial class FormularioDoRelatorio : ObservableObject
{
    private const string FormatoDoMes = "yyyy-MM";

    private OpcoesDoRelatorio _opcoes = OpcoesDoRelatorio.Vazias;
    private bool _carregando;

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Contratos { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Contrato { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Obras { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Obra { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Iniciais { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? De { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Finais { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Ate { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Tipos { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Tipo { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Etapas { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Etapa { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Condicoes { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? Condicao { get; set; }

    public void Carregar(FiltrosDoRelatorio filtros, OpcoesDoRelatorio opcoes)
    {
        _carregando = true;
        _opcoes = opcoes;
        (Contratos, Contrato) = Lista(
            "Todos os contratos", opcoes.Contratos.Select(c => new Opcao(Chave(c.Id), c.Nome)), Chave(filtros.Contrato));
        CarregarObras(filtros.Contrato, Chave(filtros.Obra));
        var meses = opcoes.Competencias;
        (Iniciais, De) = Lista(
            "De · todas", meses.Select(m => new Opcao(Chave(m), "De · " + Texto.Mes(m))), Chave(filtros.De));
        (Finais, Ate) = Lista(
            "Até · todas", meses.Select(m => new Opcao(Chave(m), "Até · " + Texto.Mes(m))), Chave(filtros.Ate));
        (Tipos, Tipo) = Lista(
            "Todos os tipos",
            Enum.GetValues<TipoDeMedicao>().Select(t => new Opcao(t.ToString(), TextosDoRelatorio.Tipo(t))),
            filtros.Tipo?.ToString());
        (Etapas, Etapa) = Lista(
            "Todas as etapas",
            Enum.GetValues<EtapaDoRelatorio>().Select(e => new Opcao(e.ToString(), TextosDoRelatorio.Etapa(e))),
            filtros.Etapa?.ToString());
        (Condicoes, Condicao) = Lista(
            "Todas as condições",
            [
                new(nameof(CondicaoDoRelatorio.SemNfs), "Medições sem NFS ligada · informativo"),
                new(nameof(CondicaoDoRelatorio.Parado), "Sem andamento há +60 dias"),
            ],
            filtros.Condicao?.ToString());
        _carregando = false;
    }

    public FiltrosDoRelatorio Rascunho() => new(
        Id(Contrato),
        Id(Obra),
        Mes(De),
        Mes(Ate),
        Enumerado<TipoDeMedicao>(Tipo),
        Enumerado<EtapaDoRelatorio>(Etapa),
        Enumerado<CondicaoDoRelatorio>(Condicao));

    // Trocar o contrato refaz a lista de obras, mantendo a obra que continua nela.
    partial void OnContratoChanged(Opcao? value)
    {
        if (!_carregando && value is not null)
        {
            var obra = Id(Obra);
            var fica = _opcoes.ObrasDo(Id(value)).Any(o => o.Id == obra);
            CarregarObras(Id(value), fica ? Chave(obra) : null);
        }
    }

    private void CarregarObras(int? contrato, string? escolhida) => (Obras, Obra) = Lista(
        "Todas as obras", _opcoes.ObrasDo(contrato).Select(o => new Opcao(Chave(o.Id), o.Nome)), escolhida);

    private static (IReadOnlyList<Opcao> Itens, Opcao Marcada) Lista(string todos, IEnumerable<Opcao> itens, string? escolhida)
    {
        List<Opcao> lista = [new(null, todos), .. itens];
        var marcada = lista.FirstOrDefault(o => o.Chave == escolhida);
        if (marcada is null)
        {
            lista.Add(marcada = new(escolhida, "Seleção indisponível"));
        }

        return (lista, marcada);
    }

    private static string? Chave(int? id) => id?.ToString(CultureInfo.InvariantCulture);

    private static string? Chave(DateOnly? mes) => mes?.ToString(FormatoDoMes, CultureInfo.InvariantCulture);

    private static int? Id(Opcao? opcao) => opcao?.Chave is { } c ? int.Parse(c, CultureInfo.InvariantCulture) : null;

    private static DateOnly? Mes(Opcao? opcao) =>
        opcao?.Chave is { } c ? DateOnly.ParseExact(c, FormatoDoMes, CultureInfo.InvariantCulture) : null;

    private static T? Enumerado<T>(Opcao? opcao)
        where T : struct, Enum => opcao?.Chave is { } c ? Enum.Parse<T>(c) : null;
}
