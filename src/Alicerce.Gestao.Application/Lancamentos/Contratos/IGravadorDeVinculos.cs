using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Application.Lancamentos.Contratos;

/// <summary>Cada envio é a lista completa; omitir um vínculo ativo é remoção e exige Super Admin.</summary>
public interface IGravadorDeVinculos
{
    Task<Resultado<bool>> DefinirCentrosAsync(int contrato, IReadOnlyList<int> centros, CancellationToken cancelamento);

    Task<Resultado<bool>> DefinirCidadesAsync(int contrato, IReadOnlyList<string> cidades, CancellationToken cancelamento);
}
