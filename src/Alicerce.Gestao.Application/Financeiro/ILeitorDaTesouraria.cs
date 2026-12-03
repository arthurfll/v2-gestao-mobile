using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Application.Financeiro;

public interface ILeitorDaTesouraria
{
    Task<Resultado<DadosDaTesouraria>> ObterAsync(CancellationToken cancelamento);
}
