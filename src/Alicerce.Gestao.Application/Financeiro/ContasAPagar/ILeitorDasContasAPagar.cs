using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

namespace Alicerce.Gestao.Application.Financeiro.ContasAPagar;

public interface ILeitorDasContasAPagar
{
    Task<Resultado<DadosDasContasAPagar>> ObterAsync(CancellationToken cancelamento);
}
