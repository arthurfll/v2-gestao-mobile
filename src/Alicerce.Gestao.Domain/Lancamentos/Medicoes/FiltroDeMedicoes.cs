namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Filtro da lista (frontend/src/paginas/Medicoes.tsx, <c>ListaMedicoes</c>). Contrato nulo = todos.</summary>
public sealed record FiltroDeMedicoes(
    int? ContratoId = null, SituacaoDasMedicoes Situacao = SituacaoDasMedicoes.AReceber, string Busca = "")
{
    public IReadOnlyList<MedicaoDaLista> Aplicar(IEnumerable<MedicaoDaLista> medicoes)
    {
        var busca = Busca.Trim().ToLowerInvariant();
        return
        [
            .. medicoes.Where(m => (ContratoId is null || m.ContratoId == ContratoId)
                && (Situacao == SituacaoDasMedicoes.Todas
                    || (Situacao == SituacaoDasMedicoes.AReceber ? m.Pendente > 0 : m.Pendente <= 0))
                && (busca.Length == 0 || new[] { m.Obra, m.Contrato, m.CodigoObra, m.Protocolo, m.Status }
                    .Any(t => (t ?? string.Empty).ToLowerInvariant().Contains(busca, StringComparison.Ordinal)))),
        ];
    }
}
