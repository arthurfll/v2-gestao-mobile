using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;

namespace Alicerce.Gestao.Application.Lancamentos.Estoques;

public interface IGravadorDeEstoque
{
    Task<Resultado<ResultadoDoEstoque>> SalvarAsync(GravacaoDeEstoque gravacao, CancellationToken cancelamento);
}
