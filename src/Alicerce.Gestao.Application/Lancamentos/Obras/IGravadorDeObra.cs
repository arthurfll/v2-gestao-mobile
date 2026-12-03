using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Application.Lancamentos.Obras;

public interface IGravadorDeObra
{
    Task<Resultado<int>> CriarAsync(DadosDaObra dados, CancellationToken cancelamento);

    Task<Resultado<bool>> AlterarAsync(int id, DadosDaObra dados, CancellationToken cancelamento);
}
