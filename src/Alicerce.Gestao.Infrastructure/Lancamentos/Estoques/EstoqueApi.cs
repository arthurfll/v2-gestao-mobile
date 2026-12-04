using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Estoques;

public sealed class EstoqueApi(ClienteApi api) : ILeitorDeEstoque, IGravadorDeEstoque
{
    private const string Rota = "/api/estoque";

    private static JsonDoEstoque Json => JsonDoEstoque.Default;

    public Task<Resultado<MesDeEstoque>> ObterAsync(DateOnly mes, CancellationToken cancelamento) =>
        api.LerAsync($"{Rota}?mes={DataDaApi.EscreverMes(mes)}", Json.MesDeEstoqueDto, Mapear, cancelamento);

    public async Task<Resultado<ResultadoDoEstoque>> SalvarAsync(GravacaoDeEstoque gravacao, CancellationToken cancelamento)
    {
        var corpo = new GravacaoDeEstoqueDto(
            DataDaApi.EscreverMes(gravacao.Mes),
            [.. gravacao.Linhas.Select(l => new LinhaDeEstoqueDto(l.ObraId, l.Valor, l.Observacao))]);
        var resposta = await api.EscreverAsync(
            HttpMethod.Put, Rota, corpo, Json.GravacaoDeEstoqueDto, Json.EstoqueGravadoDto, cancelamento);
        return resposta.Sucesso
            ? Resultado<ResultadoDoEstoque>.Ok(new(resposta.Valor.Novas, resposta.Valor.Alteradas))
            : Resultado<ResultadoDoEstoque>.Erro(resposta.Falha!);
    }

    private MesDeEstoque Mapear(MesDeEstoqueDto d) => new(
        DataDaApi.Mes(d.Mes),
        [.. d.Obras.Select(o => new ObraNoEstoque(
            o.ObraId, o.Obra, o.Contrato, o.Ativa, o.Valor, o.Observacao, o.Anterior,
            DataDaApi.MesOpcional(o.MesAnterior)))],
        d.Lancado, d.SalvoPor, DataDaApi.InstanteOpcional(d.SalvoEm),
        [.. d.MesesLancados.Select(DataDaApi.Mes)],
        d.PodeEditar && !api.SomenteLeitura);
}
