using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

public sealed class ContasAPagarNaoIntegradas : ILeitorDasContasAPagar
{
    public Task<Resultado<DadosDasContasAPagar>> ObterAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<DadosDasContasAPagar>();
}
