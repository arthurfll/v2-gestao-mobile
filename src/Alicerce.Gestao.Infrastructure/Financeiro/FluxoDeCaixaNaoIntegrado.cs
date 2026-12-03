using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro;

public sealed class FluxoDeCaixaNaoIntegrado : ILeitorDoFluxoDeCaixa
{
    public Task<Resultado<DadosDoFluxo>> ObterAsync(CancellationToken cancelamento) => AindaNaoIntegrado.Resposta<DadosDoFluxo>();
}
