using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

/// <summary>O estado é consultado enquanto o pedido anda: nunca passa pela memória.</summary>
public sealed class AtualizacaoDoErpApi(ClienteApi api) : ILeitorDaAtualizacaoDoErp, IPedidoDeAtualizacaoDoErp
{
    private const string Rota = "/api/atualizacao";

    private static JsonDoAcompanhamento Json => JsonDoAcompanhamento.Default;

    public async Task<Resultado<EstadoDaAtualizacao>> ObterEstadoAsync(CancellationToken cancelamento) =>
        Ler(await api.ObterAsync(Rota, Json.EstadoDaAtualizacaoDto, cancelamento));

    public async Task<Resultado<EstadoDaAtualizacao>> PedirAsync(CancellationToken cancelamento) =>
        Ler(await api.EscreverAsync(
            HttpMethod.Post, Rota, new PedidoVazioDto(), Json.PedidoVazioDto, Json.EstadoDaAtualizacaoDto, cancelamento));

    private Resultado<EstadoDaAtualizacao> Ler(Resultado<EstadoDaAtualizacaoDto> resposta)
    {
        if (!resposta.Sucesso)
        {
            return Resultado<EstadoDaAtualizacao>.Erro(resposta.Falha!);
        }

        try
        {
            var d = resposta.Valor;
            return Resultado<EstadoDaAtualizacao>.Ok(new(
                DataDaApi.InstanteOpcional(d.DadosEm), d.Pode && !api.SomenteLeitura,
                d.Ultima is { } u
                    ? new(Situacao(u.Status), DataDaApi.Instante(u.PedidoEm), DataDaApi.InstanteOpcional(u.ConcluidoEm), u.Mensagem, u.Por)
                    : null));
        }
        catch (FormatException)
        {
            return Resultado<EstadoDaAtualizacao>.Erro(TipoDeFalha.Servidor, "O servidor devolveu uma resposta inesperada.");
        }
    }

    private static SituacaoDoPedido Situacao(string status) => status switch
    {
        "PEDIDA" => SituacaoDoPedido.Pedida,
        "RODANDO" => SituacaoDoPedido.Rodando,
        "OK" => SituacaoDoPedido.Ok,
        "ERRO" => SituacaoDoPedido.Erro,
        _ => throw new FormatException("Situação de pedido desconhecida."),
    };
}
