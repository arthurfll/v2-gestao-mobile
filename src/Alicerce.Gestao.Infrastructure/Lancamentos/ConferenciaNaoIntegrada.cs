using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos;

public sealed class ConferenciaNaoIntegrada : IConferenciaDaMigracao
{
    public Task<Resultado<IReadOnlyList<ItemDaConferencia>>> ListarAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<IReadOnlyList<ItemDaConferencia>>();

    public Task<Resultado<bool>> DecidirAsync(int id, DecisaoDaConferencia decisao, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();
}
