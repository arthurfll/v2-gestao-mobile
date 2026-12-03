namespace Alicerce.Gestao.Presentation.Contratos.Painel;

/// <summary>Mantém abertos, depois de uma atualização, os itens que estavam abertos.</summary>
public static class Abertos
{
    public static IReadOnlyList<ItemDeContratos> Manter(IReadOnlyList<ItemDeContratos> antes, IReadOnlyList<ItemDeContratos> depois)
    {
        var abertos = antes.Where(i => i.Aberto).Select(i => i.Chave).ToHashSet(StringComparer.Ordinal);
        foreach (var item in depois)
        {
            item.Aberto = abertos.Contains(item.Chave);
        }

        return depois;
    }
}
