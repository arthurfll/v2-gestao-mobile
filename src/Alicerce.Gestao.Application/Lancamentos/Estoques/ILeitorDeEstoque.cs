using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;

namespace Alicerce.Gestao.Application.Lancamentos.Estoques;

public interface ILeitorDeEstoque
{
    /// <param name="mes">Primeiro dia do mês.</param>
    Task<Resultado<MesDeEstoque>> ObterAsync(DateOnly mes, CancellationToken cancelamento);
}
