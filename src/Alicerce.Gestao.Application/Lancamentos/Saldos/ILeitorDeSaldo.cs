using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Application.Lancamentos.Saldos;

public interface ILeitorDeSaldo
{
    /// <param name="data">Nulo pede o dia de hoje.</param>
    Task<Resultado<DiaDeSaldo>> ObterDiaAsync(DateOnly? data, CancellationToken cancelamento);

    Task<Resultado<IReadOnlyList<EventoDeSaldo>>> ObterHistoricoAsync(CancellationToken cancelamento);
}
