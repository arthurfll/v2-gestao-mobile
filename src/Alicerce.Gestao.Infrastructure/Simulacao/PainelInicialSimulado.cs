using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Números inventados, sem relação com a empresa (docs/adr/0005).</summary>
public sealed class PainelInicialSimulado(TimeProvider relogio) : ILeitorDoPainelInicial
{
    private static readonly decimal[] Liquidos = [180_000m, -940_000m, -1_650_000m, 720_000m, 260_000m, -1_380_000m, -110_000m];

    public Task<Resultado<PainelInicial>> ObterAsync(CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        var hoje = DateOnly.FromDateTime(relogio.GetUtcNow().Date);
        var primeiroDoMes = new DateOnly(hoje.Year, hoje.Month, 1);
        var meses = Liquidos
            .Select((valor, i) => new ResultadoDoMes(
                primeiroDoMes.AddMonths(i - (Liquidos.Length - 1)), valor, i == Liquidos.Length - 1))
            .ToList();

        return Task.FromResult(Resultado<PainelInicial>.Ok(new PainelInicial(
            hoje,
            ParteDoPainel<ResumoFinanceiro>.Com(
                new(-1_250_000m, false, "O caixa cobre as próximas 13 semanas", meses)),
            ParteDoPainel<ResumoContratos>.Com(new(8_500_000m, "R$ 1,1 mi parados há +60 dias no órgão",
            [
                new(EtapaAReceber.SemProtocolo, 1_200_000m),
                new(EtapaAReceber.NoOrgao, 6_400_000m),
                new(EtapaAReceber.Reajustes, 900_000m),
            ])),
            ParteDoPainel<ResumoCompras>.Com(new(12_400_000m, false, "37 itens atrasados — R$ 420 mil")))));
    }
}
