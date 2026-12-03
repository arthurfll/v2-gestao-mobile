using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos;

public sealed class EstoqueNaoIntegrado : ILeitorDeEstoque, IGravadorDeEstoque
{
    public Task<Resultado<MesDeEstoque>> ObterAsync(DateOnly mes, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<MesDeEstoque>();

    public Task<Resultado<ResultadoDoEstoque>> SalvarAsync(GravacaoDeEstoque gravacao, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ResultadoDoEstoque>();
}
