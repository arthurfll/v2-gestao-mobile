using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Obras;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Obras;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos;

public sealed class ObrasNaoIntegradas : IGravadorDeObra, ILeitorDeCentrosDeCusto
{
    public Task<Resultado<IReadOnlyList<CentroDeCusto>>> ListarCentrosAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<IReadOnlyList<CentroDeCusto>>();

    public Task<Resultado<int>> CriarAsync(DadosDaObra dados, CancellationToken cancelamento) => AindaNaoIntegrado.Resposta<int>();

    public Task<Resultado<bool>> AlterarAsync(int id, DadosDaObra dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();
}
