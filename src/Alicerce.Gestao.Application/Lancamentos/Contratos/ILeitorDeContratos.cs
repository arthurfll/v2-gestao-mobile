using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Application.Lancamentos.Contratos;

public interface ILeitorDeContratos
{
    Task<Resultado<ListaDeContratos>> ListarAsync(CancellationToken cancelamento);

    Task<Resultado<DetalheDoContrato>> ObterAsync(int id, CancellationToken cancelamento);
}
