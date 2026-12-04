using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

public sealed class ContasAPagarApi(ClienteApi api) : ILeitorDasContasAPagar
{
    public Task<Resultado<DadosDasContasAPagar>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/contaspagar", JsonDasContasAPagar.Default.ContasAPagarDto, Mapear, cancelamento);

    internal static DadosDasContasAPagar Mapear(ContasAPagarDto d) => new(
        DataDaApi.Dia(d.Hoje),
        [.. d.T.Select(t => new Titulo(
            DataDaApi.Dia(t.D), t.V, t.F, t.C, t.G, t.S, t.N, t.H, t.E, t.Doc, t.Empresa ?? string.Empty,
            t.ChaveDocumento ?? string.Empty, t.ChaveObrigacao ?? string.Empty, t.Ge,
            t.Cr is { } c ? Credito(c) : null))],
        [.. d.DivPaga.Select(p => new PagamentoDeDivida(DataDaApi.Mes(p.M), p.F, p.G, p.V))],
        [.. d.Creditos.Select(Credito)],
        [.. d.Limites.Select(l => new LimiteBancario(l.B, l.Emp, l.Lim, l.Uso, DataDaApi.Dia(l.D)))],
        new CaixaDisponivel(d.Caixa.EmConta, d.Caixa.Folga, DataDaApi.DiaOpcional(d.Caixa.D)),
        d.Recebido12m,
        [.. d.Obras.Select(o => new ObraAReceber(o.Contrato, o.Centros, o.AReceber))],
        d.CentrosExcluidos);

    private static CreditoNoCaixa Credito(CreditoDto c) => new(c.F, DataDaApi.Dia(c.D), c.V);
}
