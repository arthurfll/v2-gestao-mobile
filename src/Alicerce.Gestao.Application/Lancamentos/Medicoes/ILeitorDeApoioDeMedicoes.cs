using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Application.Lancamentos.Medicoes;

public interface ILeitorDeApoioDeMedicoes
{
    Task<Resultado<ApoioDeMedicoes>> ObterApoioAsync(CancellationToken cancelamento);
}
