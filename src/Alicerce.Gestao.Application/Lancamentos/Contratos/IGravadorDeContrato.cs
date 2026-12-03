using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Application.Lancamentos.Contratos;

public interface IGravadorDeContrato
{
    Task<Resultado<int>> CriarAsync(DadosDoContrato dados, CancellationToken cancelamento);

    /// <returns>Falso quando nada mudou e nada foi gravado.</returns>
    Task<Resultado<bool>> AlterarAsync(int id, DadosDoContrato dados, CancellationToken cancelamento);
}
