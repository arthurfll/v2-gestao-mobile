using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.Application.Financeiro;

public interface ILeitorDoFluxoDeCaixa
{
    Task<Resultado<DadosDoFluxo>> ObterAsync(CancellationToken cancelamento);
}
