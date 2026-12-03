using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Application.Lancamentos.Medicoes;

public interface IGravadorDeMedicao
{
    /// <returns>O identificador da medição criada.</returns>
    Task<Resultado<int>> CriarAsync(DadosDaMedicao dados, CancellationToken cancelamento);

    /// <returns>Falso quando nada mudou e nada foi gravado.</returns>
    Task<Resultado<bool>> AlterarAsync(int id, DadosDaMedicao dados, CancellationToken cancelamento);
}
