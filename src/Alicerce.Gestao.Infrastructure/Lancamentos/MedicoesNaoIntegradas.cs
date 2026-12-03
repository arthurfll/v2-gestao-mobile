using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos;

public sealed class MedicoesNaoIntegradas
    : ILeitorDeApoioDeMedicoes, ILeitorDeMedicoes, ICalculadoraDeRetencao, IGravadorDeMedicao, IIgnoradorDeObraDoRobo
{
    public Task<Resultado<ApoioDeMedicoes>> ObterApoioAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ApoioDeMedicoes>();

    public Task<Resultado<ListaDeMedicoes>> ListarAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ListaDeMedicoes>();

    public Task<Resultado<DetalheDaMedicao>> ObterAsync(int id, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<DetalheDaMedicao>();

    public Task<Resultado<CalculoDeRetencao>> CalcularAsync(DadosDaMedicao dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<CalculoDeRetencao>();

    public Task<Resultado<int>> CriarAsync(DadosDaMedicao dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<int>();

    public Task<Resultado<bool>> AlterarAsync(int id, DadosDaMedicao dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<bool>();

    public Task<Resultado<bool>> IgnorarAsync(string codigo, CancellationToken cancelamento) => AindaNaoIntegrado.Resposta<bool>();
}
