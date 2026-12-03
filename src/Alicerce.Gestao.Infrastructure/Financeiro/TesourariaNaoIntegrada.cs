using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro;

public sealed class TesourariaNaoIntegrada : ILeitorDaTesouraria
{
    public Task<Resultado<DadosDaTesouraria>> ObterAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<DadosDaTesouraria>();
}
