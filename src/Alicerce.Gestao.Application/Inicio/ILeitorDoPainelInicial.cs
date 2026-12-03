using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Application.Inicio;

public interface ILeitorDoPainelInicial
{
    Task<Resultado<PainelInicial>> ObterAsync(CancellationToken cancelamento);
}
