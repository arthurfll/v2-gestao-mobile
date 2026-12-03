using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos;

public sealed class ContratosNaoIntegrados : ILeitorDeContratos, IGravadorDeContrato, IGravadorDeAditivo, IGravadorDeVinculos
{
    public Task<Resultado<ListaDeContratos>> ListarAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ListaDeContratos>();

    public Task<Resultado<DetalheDoContrato>> ObterAsync(int id, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<DetalheDoContrato>();

    public Task<Resultado<int>> CriarAsync(DadosDoContrato dados, CancellationToken cancelamento) => AindaNaoIntegrado.Resposta<int>();

    public Task<Resultado<bool>> AlterarAsync(int id, DadosDoContrato dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();

    public Task<Resultado<bool>> IncluirAsync(int contrato, DadosDoAditivo aditivo, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();

    public Task<Resultado<bool>> RemoverAsync(int contrato, int aditivo, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();

    public Task<Resultado<bool>> DefinirCentrosAsync(int contrato, IReadOnlyList<int> centros, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();

    public Task<Resultado<bool>> DefinirCidadesAsync(int contrato, IReadOnlyList<string> cidades, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();
}
