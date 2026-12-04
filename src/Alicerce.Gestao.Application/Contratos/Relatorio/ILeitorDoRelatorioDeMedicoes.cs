using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.Relatorio;

namespace Alicerce.Gestao.Application.Contratos.Relatorio;

public interface ILeitorDoRelatorioDeMedicoes
{
    Task<Resultado<RelatorioDeMedicoes>> ObterAsync(FiltrosDoRelatorio filtros, CancellationToken cancelamento);
}
