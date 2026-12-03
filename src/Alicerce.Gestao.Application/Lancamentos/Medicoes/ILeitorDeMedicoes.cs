using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Application.Lancamentos.Medicoes;

public interface ILeitorDeMedicoes
{
    Task<Resultado<ListaDeMedicoes>> ListarAsync(CancellationToken cancelamento);

    Task<Resultado<DetalheDaMedicao>> ObterAsync(int id, CancellationToken cancelamento);
}
