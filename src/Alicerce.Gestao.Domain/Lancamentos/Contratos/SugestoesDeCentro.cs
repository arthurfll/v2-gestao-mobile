using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Centros oferecidos ao vincular: nome ou código do G90 / Informakon, sem os já vinculados.</summary>
public static class SugestoesDeCentro
{
    public const int Maximo = 12;

    public static IReadOnlyList<CentroDeCusto> Para(string busca, IEnumerable<CentroDeCusto> todos, IReadOnlySet<int> vinculados)
    {
        var texto = busca.ToLowerInvariant();
        return
        [
            .. todos.Where(c => !vinculados.Contains(c.Sk) && new[] { c.Nome, c.G90, c.Informakon }
                    .Any(t => t is not null && t.ToLowerInvariant().Contains(texto, StringComparison.Ordinal)))
                .Take(Maximo),
        ];
    }
}
