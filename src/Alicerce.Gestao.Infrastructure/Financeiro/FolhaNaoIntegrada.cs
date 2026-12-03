using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro;

public sealed class FolhaNaoIntegrada : ILeitorDaFolha
{
    public Task<Resultado<DadosDaFolha>> ObterAsync(CancellationToken cancelamento) => AindaNaoIntegrado.Resposta<DadosDaFolha>();
}
