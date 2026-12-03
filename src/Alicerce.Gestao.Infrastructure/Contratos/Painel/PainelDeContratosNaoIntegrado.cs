using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

public sealed class PainelDeContratosNaoIntegrado : ILeitorDoPainelDeContratos
{
    public Task<Resultado<DadosDeContratos>> ObterAsync(CancellationToken cancelamento) => AindaNaoIntegrado.Resposta<DadosDeContratos>();
}
