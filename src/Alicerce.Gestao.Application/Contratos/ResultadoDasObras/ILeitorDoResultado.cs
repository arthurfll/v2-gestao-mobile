using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Application.Contratos.ResultadoDasObras;

public interface ILeitorDoResultado
{
    Task<Resultado<DadosDoResultado>> ObterAsync(CancellationToken cancelamento);
}
