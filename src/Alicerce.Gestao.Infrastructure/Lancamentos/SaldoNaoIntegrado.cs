using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos;

public sealed class SaldoNaoIntegrado : ILeitorDeSaldo, IGravadorDeSaldo, ICadastroDeContasBancarias
{
    public Task<Resultado<DiaDeSaldo>> ObterDiaAsync(DateOnly? data, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<DiaDeSaldo>();

    public Task<Resultado<IReadOnlyList<EventoDeSaldo>>> ObterHistoricoAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<IReadOnlyList<EventoDeSaldo>>();

    public Task<Resultado<ResultadoDaGravacao>> SalvarDiaAsync(GravacaoDoDia dia, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ResultadoDaGravacao>();

    public Task<Resultado<IReadOnlyList<ContaCadastrada>>> ListarAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<IReadOnlyList<ContaCadastrada>>();

    public Task<Resultado<ContaCadastrada>> CriarAsync(DadosDaConta dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ContaCadastrada>();

    public Task<Resultado<ContaCadastrada>> EditarAsync(int id, DadosDaConta dados, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<ContaCadastrada>();
}
