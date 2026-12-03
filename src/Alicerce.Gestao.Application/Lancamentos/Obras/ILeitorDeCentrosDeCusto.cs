using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Application.Lancamentos.Obras;

public interface ILeitorDeCentrosDeCusto
{
    /// <summary>Centros do DataMart, com o contrato a que cada um já pertence.</summary>
    Task<Resultado<IReadOnlyList<CentroDeCusto>>> ListarCentrosAsync(CancellationToken cancelamento);
}
