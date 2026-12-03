using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;

namespace Alicerce.Gestao.Application.Contratos.AReceber;

public interface ILeitorDoAcompanhamento
{
    Task<Resultado<DadosDoAcompanhamento>> ObterAsync(CancellationToken cancelamento);
}
