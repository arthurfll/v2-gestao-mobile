using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Application.Lancamentos.Contratos;

public interface IGravadorDeAditivo
{
    Task<Resultado<bool>> IncluirAsync(int contrato, DadosDoAditivo aditivo, CancellationToken cancelamento);

    /// <summary>Remoção lógica (fica no histórico). Só o Super Admin.</summary>
    Task<Resultado<bool>> RemoverAsync(int contrato, int aditivo, CancellationToken cancelamento);
}
