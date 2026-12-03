using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

namespace Alicerce.Gestao.Application.Financeiro;

public interface ILeitorDaFolha
{
    Task<Resultado<DadosDaFolha>> ObterAsync(CancellationToken cancelamento);
}
