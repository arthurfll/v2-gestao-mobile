using System.Globalization;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

public sealed class AcompanhamentoApi(ClienteApi api) : ILeitorDoAcompanhamento, ILeitorDeDocumentosDaMedicao
{
    private const string Rota = "/api/acompanhamento";

    private static JsonDoAcompanhamento Json => JsonDoAcompanhamento.Default;

    public Task<Resultado<DadosDoAcompanhamento>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync(Rota, Json.AcompanhamentoDto, Mapear, cancelamento);

    public Task<Resultado<IReadOnlyList<NotaFiscalDaMedicao>>> NotasAsync(int medicao, CancellationToken cancelamento) =>
        api.LerAsync<List<NotaFiscalDto>, IReadOnlyList<NotaFiscalDaMedicao>>(
            string.Create(CultureInfo.InvariantCulture, $"{Rota}/notas/{medicao}"), Json.ListNotaFiscalDto,
            notas => [.. notas.Select(n => new NotaFiscalDaMedicao(
                n.Numero, n.Regra, DataDaApi.Dia(n.Data), n.Valor, n.Liquido, n.Aberto, n.Texto, n.Empenho))],
            cancelamento);

    public Task<Resultado<IReadOnlyList<RecebimentoNoErp>>> RecebimentosAsync(int medicao, CancellationToken cancelamento) =>
        api.LerAsync<List<RecebimentoNoErpDto>, IReadOnlyList<RecebimentoNoErp>>(
            string.Create(CultureInfo.InvariantCulture, $"{Rota}/recebimentos/{medicao}"), Json.ListRecebimentoNoErpDto,
            lista => [.. lista.Select(r => new RecebimentoNoErp(
                DataDaApi.Dia(r.Data), r.Valor, r.Fonte, r.Base, r.Titulo, r.Historico))],
            cancelamento);

    internal static DadosDoAcompanhamento Mapear(AcompanhamentoDto d) => new(
        DataDaApi.Dia(d.Hoje),
        [.. d.Receber.Select(m => new MedicaoAReceber(
            m.Id, m.Contrato, m.Obra, m.Bm, Tipo(m.Tipo), DataDaApi.Dia(m.Competencia), m.Bruto, m.AReceber, m.Recebido,
            DataDaApi.DiaOpcional(m.UltimoRecebimento), m.IdStatus, m.Status, m.Protocolada, m.Processo, m.Protocolo,
            m.Unidade, m.Situacao, DataDaApi.DiaOpcional(m.Tramitou), DataDaApi.DiaOpcional(m.Entrega), m.Orgao,
            m.Mudou is { } u ? new UltimaMudanca(DataDaApi.HoraLocal(u.Quando), u.Autor, u.Texto, u.Carga) : null))],
        [.. d.Contratos.Select(k => new ContratoAReceber(
            k.Id, k.Nome, k.ValorAtualizado, k.MedidoBruto, k.Medido, k.Recebido))],
        [.. d.Mensal.Select(m => new MesAcompanhado(DataDaApi.Mes(m.Mes), m.Medido, m.Recebido))],
        [.. d.Recebimentos.Select(r => new RecebimentoRecente(
            DataDaApi.Dia(r.Data), r.Valor, r.Fonte, r.Base, r.Medicao, r.Obra, r.Bm, Tipo(r.Tipo)))],
        DataDaApi.InstanteOpcional(d.ErpLidoEm),
        [.. d.Eventos.Select(e => new EventoDeMedicao(
            DataDaApi.HoraLocal(e.Quando), e.Medicao, e.Obra, e.Bm, Tipo(e.Tipo), e.Autor,
            [.. e.Mudancas.Select(m => new Mudanca(m.Tipo, m.Texto))]))],
        string.IsNullOrEmpty(d.RoboVistoEm) ? null : DataDaApi.HoraLocal(d.RoboVistoEm),
        d.ReajustesPagos,
        [.. d.ListaDePagos.Select(r => new ReajustePago(
            r.Id, r.Contrato, r.Obra, r.Bm, DataDaApi.Dia(r.Competencia), r.Liquido, r.Protocolo,
            DataDaApi.DiaOpcional(r.PagoEm)))]);

    private static TipoDeMedicao Tipo(string tipo) => tipo switch
    {
        "MEDICAO" => TipoDeMedicao.Medicao,
        "REAJUSTE" => TipoDeMedicao.Reajuste,
        _ => throw new FormatException("Tipo de medição desconhecido."),
    };
}
