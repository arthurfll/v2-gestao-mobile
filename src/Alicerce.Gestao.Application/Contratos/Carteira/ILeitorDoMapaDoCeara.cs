using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.Carteira;

namespace Alicerce.Gestao.Application.Contratos.Carteira;

/// <summary>Contornos dos municípios do Ceará.</summary>
public interface ILeitorDoMapaDoCeara
{
    Task<Resultado<IReadOnlyList<MunicipioDoMapa>>> ObterAsync(CancellationToken cancelamento);
}
