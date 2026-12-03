using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Application.Contratos.Painel;

/// <summary>Os dados das telas Carteira e Por obra.</summary>
public interface ILeitorDoPainelDeContratos
{
    Task<Resultado<DadosDeContratos>> ObterAsync(CancellationToken cancelamento);
}
