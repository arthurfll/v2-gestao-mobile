using System.Globalization;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Filtro da lista (frontend/src/paginas/Contratos.tsx). Situação nula = todos.</summary>
public sealed record FiltroDeContratos(SituacaoDoContrato? Situacao = SituacaoDoContrato.Ativa, string Busca = "")
{
    public IReadOnlyList<ResumoDeContrato> Aplicar(IEnumerable<ResumoDeContrato> contratos)
    {
        var busca = Busca.Trim().ToLowerInvariant();
        return
        [
            .. contratos.Where(k => (Situacao is null || k.Situacao == Situacao)
                && (busca.Length == 0
                    || new[] { k.Nome, k.Contratante, k.Num?.ToString(CultureInfo.InvariantCulture), k.NumeroOficial }
                        .Concat(k.Cidades).Concat(k.Centros)
                        .Any(t => (t ?? string.Empty).ToLowerInvariant().Contains(busca, StringComparison.Ordinal)))),
        ];
    }
}
