using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FluxoDeCaixa;

public sealed class FluxoDeCaixaApi(ClienteApi api) : ILeitorDoFluxoDeCaixa
{
    public Task<Resultado<DadosDoFluxo>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/fluxo", JsonDoFluxo.Default.FluxoDto, Mapear, cancelamento);

    internal static DadosDoFluxo Mapear(FluxoDto d) => new(
        DataDaApi.Dia(d.Hoje),
        // [data, valor, beneficiário, obra, grupo, subgrupo, ERP, tipo, tipo do documento, nº do título, histórico]
        [.. d.P.Select(l => new LinhaPosicional(l, 11)).Select(x => new Saida(
            x.Dia(0), x.Valor(1), x.Texto(2), d.Obras[x.Inteiro(3)], d.Grupos[x.Inteiro(4)], d.Subs[x.Inteiro(5)],
            x.Texto(6), x.Texto(7), x.Texto(9), x.Texto(10)))],
        // [data, valor, tipo, assunto, centro, ERP, histórico, cliente]
        [.. d.E.Select(l => new LinhaPosicional(l, 8)).Select(x => new Entrada(
            x.Dia(0), x.Valor(1), x.Texto(2), x.Texto(3), x.Texto(4), x.Texto(5), x.Texto(6), x.Texto(7)))],
        d.F.ToDictionary(p => p.Key, p => new Beneficiario(p.Value.N, p.Value.Outros, p.Value.Ab, p.Value.Venc)),
        d.CentrosExcluidos);
}
