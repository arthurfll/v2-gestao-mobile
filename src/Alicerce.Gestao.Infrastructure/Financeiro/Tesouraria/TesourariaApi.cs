using System.Text.Json;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

public sealed class TesourariaApi(ClienteApi api) : ILeitorDaTesouraria
{
    public Task<Resultado<DadosDaTesouraria>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/tesouraria", JsonDaTesouraria.Default.TesourariaDto, Mapear, cancelamento);

    internal static DadosDaTesouraria Mapear(TesourariaDto d) => new(
        DataDaApi.Dia(d.Hoje),
        [.. d.Contas.Select(c => new ContaNaTesouraria(
            c.Empresa, c.Banco, c.Descricao, c.LimiteTotal, c.LimiteUtilizado, c.AplicadoLivre, c.AplicadoBloqueado,
            c.SaldoEmConta, DataDaApi.Dia(c.Data)))],
        [.. d.Estoque.Select(e => new EstoqueNaObra(e.Obra, e.Contrato, e.V, DataDaApi.Mes(e.Mes)))],
        [.. d.Receber.Select(r => new ItemAReceber(
            r.Contrato, r.Numero, r.Obra, r.Bm, r.Tipo, r.Protocolada, DataDaApi.Dia(r.Competencia), r.Bruto, r.V))],
        [.. d.Vencidos.Select(v => new Vencido(v.Fonte, v.Idade, v.NaoAdiavel, v.V))],
        [.. d.PagarSemanas.Select(s => new SemanaAPagar(s.Adiavel, s.NaoAdiavel))],
        [.. Linhas(d.PagarGrupos, 2).Select(g => new GrupoDeDespesa(g.Texto(0), g.Valor(1)))],
        [.. d.Realizado.Select(m => new MesRealizado(DataDaApi.Mes(m.Mes), m.Entradas, m.Saidas))],
        [.. d.RealizadoSemanas.Select(s => new SemanaRealizada(DataDaApi.Dia(s.Inicio), s.Entradas, s.Saidas))],
        [.. Linhas(d.Titulos, 8).Select(t => new TituloAPagar(
            t.Dia(0), t.Texto(1), t.Valor(2), t.Texto(3), t.Texto(4), t.Texto(5), t.Texto(6), t.Inteiro(7) == 1))],
        [.. Linhas(d.SaidasMeses, 3).Select(m => new SaidaDoMes(m.Mes(0), m.Valor(1), m.Valor(2)))],
        [.. Linhas(d.Medido, 3).Select(m => new MedidoNoMes(m.Mes(0), m.Valor(1), m.Inteiro(2)))],
        [.. Linhas(d.CurvaReceb, 2).Select(p => new PontoDaCurva(p.Inteiro(0), p.Valor(1)))],
        [.. Linhas(d.GastoObras, 3).Select(ValorDaObra)],
        [.. Linhas(d.MedidoObras, 3).Select(ValorDaObra)],
        d.CentroContrato,
        d.CentrosExcluidos,
        DataDaApi.InstanteOpcional(d.ErpAtualizado));

    private static IEnumerable<LinhaPosicional> Linhas(List<JsonElement> linhas, int colunas) =>
        linhas.Select(l => new LinhaPosicional(l, colunas));

    private static ValorDaObraNoMes ValorDaObra(LinhaPosicional g) => new(g.Texto(0), g.Mes(1), g.Valor(2));
}
