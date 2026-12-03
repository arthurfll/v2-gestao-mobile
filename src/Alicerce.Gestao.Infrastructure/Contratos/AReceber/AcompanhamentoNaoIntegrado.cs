using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

public sealed class AcompanhamentoNaoIntegrado
    : ILeitorDoAcompanhamento, ILeitorDeDocumentosDaMedicao, ILeitorDaAtualizacaoDoErp, IPedidoDeAtualizacaoDoErp
{
    public Task<Resultado<DadosDoAcompanhamento>> ObterAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<DadosDoAcompanhamento>();

    public Task<Resultado<IReadOnlyList<NotaFiscalDaMedicao>>> NotasAsync(int medicao, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<IReadOnlyList<NotaFiscalDaMedicao>>();

    public Task<Resultado<IReadOnlyList<RecebimentoNoErp>>> RecebimentosAsync(int medicao, CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<IReadOnlyList<RecebimentoNoErp>>();

    public Task<Resultado<EstadoDaAtualizacao>> ObterEstadoAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<EstadoDaAtualizacao>();

    public Task<Resultado<EstadoDaAtualizacao>> PedirAsync(CancellationToken cancelamento) =>
        AindaNaoIntegrado.Resposta<EstadoDaAtualizacao>();
}
