using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Application.Lancamentos.Medicoes;

public interface IConferenciaDaMigracao
{
    Task<Resultado<IReadOnlyList<ItemDaConferencia>>> ListarAsync(CancellationToken cancelamento);

    Task<Resultado<bool>> DecidirAsync(int id, DecisaoDaConferencia decisao, CancellationToken cancelamento);
}
