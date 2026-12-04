using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Inicio;

public sealed record ResumoContratos(decimal AReceber, string Alerta, IReadOnlyList<ValorDaEtapa> Etapas)
{
    /// <summary>A porta Contratos de frontend/src/paginas/Inicio.tsx, sobre o modelo das telas de contratos.</summary>
    public static ResumoContratos De(ModeloDeContratos modelo)
    {
        List<MedicaoAnalisada> pendentes = [.. modelo.Medicoes.Where(m => m.Pendente > 0)];
        decimal Soma(Func<MedicaoAnalisada, bool> filtro) => pendentes.Where(filtro).Sum(m => m.Pendente);

        return new(
            Soma(_ => true),
            $"{Moeda.Compacto(Soma(m => m.Nivel == 3), 1)} parados há +60 dias no órgão",
            [
                new(EtapaAReceber.SemProtocolo, Soma(m => !m.Reajuste && !m.NoOrgao)),
                new(EtapaAReceber.NoOrgao, Soma(m => !m.Reajuste && m.NoOrgao)),
                new(EtapaAReceber.Reajustes, Soma(m => m.Reajuste)),
            ]);
    }
}
