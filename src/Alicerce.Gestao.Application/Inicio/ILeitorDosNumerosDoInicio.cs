using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Application.Inicio;

public interface ILeitorDosNumerosDoInicio
{
    Task<Resultado<NumerosDoInicio>> ObterAsync(CancellationToken cancelamento);
}
