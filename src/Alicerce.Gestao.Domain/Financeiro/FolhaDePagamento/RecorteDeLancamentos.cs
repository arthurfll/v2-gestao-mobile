namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Os lançamentos de um mês, maiores primeiro.</summary>
public sealed record RecorteDeLancamentos(string Titulo, IReadOnlyList<LancamentoDaFolha> Lancamentos)
{
    public IReadOnlyList<TipoNaGaveta> Tipos { get; } = [.. Lancamentos
        .GroupBy(l => l.Categoria)
        .Select(g => new TipoNaGaveta(g.Key, g.Sum(l => l.Valor), g.Count()))
        .OrderByDescending(t => t.Valor)];
}
