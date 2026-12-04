using System.Globalization;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Relatorio;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Relatorio;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

public sealed class RelatorioDeMedicoesApi(ClienteApi api) : ILeitorDoRelatorioDeMedicoes
{
    private const string Rota = "/api/acompanhamento/relatorio";

    // Os textos que o servidor aceita (TIPOS, ETAPAS, CONDICOES e KPIS), na ordem dos enums.
    private static readonly string[] Tipos = ["MEDICAO", "REAJUSTE"];
    private static readonly string[] Etapas = ["empresa", "analise", "empenho", "pagamento"];
    private static readonly string[] Condicoes = ["semnfs", "parado"];
    private static readonly string[] Indicadores = ["protocolo", "parado", "medicao", "reajuste"];

    public Task<Resultado<RelatorioDeMedicoes>> ObterAsync(FiltrosDoRelatorio filtros, CancellationToken cancelamento) =>
        api.LerAsync(Caminho(filtros), JsonDoRelatorio.Default.RelatorioDto, Mapear, cancelamento);

    /// <summary>Consulta canônica: só os filtros definidos, sempre na mesma ordem (<c>escreverUrl</c>).</summary>
    internal static string Caminho(FiltrosDoRelatorio f)
    {
        (string Nome, string? Valor)[] campos =
        [
            ("contrato", f.Contrato?.ToString(CultureInfo.InvariantCulture)),
            ("obra", f.Obra?.ToString(CultureInfo.InvariantCulture)),
            ("de", f.De is { } de ? DataDaApi.EscreverMes(de) : null),
            ("ate", f.Ate is { } ate ? DataDaApi.EscreverMes(ate) : null),
            ("tipo", f.Tipo is { } tipo ? Tipos[(int)tipo] : null),
            ("etapa", f.Etapa is { } etapa ? Etapas[(int)etapa] : null),
            ("condicao", f.Condicao is { } condicao ? Condicoes[(int)condicao] : null),
            ("kpi", f.Indicador is { } indicador ? Indicadores[(int)indicador] : null),
        ];
        var consulta = string.Join('&', campos.Where(c => c.Valor is not null).Select(c => $"{c.Nome}={c.Valor}"));
        return consulta.Length == 0 ? Rota : $"{Rota}?{consulta}";
    }

    internal static RelatorioDeMedicoes Mapear(RelatorioDto d) => new(
        DataDaApi.Instante(d.ExtraidoEm),
        DataDaApi.InstanteOpcional(d.ErpLidoEm),
        d.Fonte,
        Filtros(d.Filtros),
        new(
            [.. d.Opcoes.Contratos.Select(c => new ContratoDoFiltro(c.Id, c.Nome))],
            [.. d.Opcoes.Obras.Select(o => new ObraDoFiltro(o.Id, o.Nome, o.Contrato))],
            [.. d.Opcoes.Competencias.Select(DataDaApi.Mes)]),
        new(d.Totais.Total, d.Totais.Medicao, d.Totais.Reajuste, d.Totais.SemProtocolo, d.Totais.Parado, d.Totais.Quantidade),
        new(d.Lista.Quantidade, d.Lista.Saldo, d.Lista.Bruto, d.Lista.RetencaoInformada, d.Lista.SemRetencaoInformada,
            d.Lista.Recebido),
        [.. d.Grupos.Select(g => new GrupoDoRelatorio(
            g.Chave, g.Rotulo, g.Nup, g.Subtotal, g.SaldoDoNup,
            [.. (g.BmsDoNup ?? []).Select(b => new BmDoNup(b.Id, b.Bm, b.Obra, b.Saldo))],
            [.. g.Linhas.Select(Linha)]))]);

    private static LinhaDoRelatorio Linha(LinhaDto l) => new(
        l.Id, l.Contrato, l.Obra, l.Bm, Tipo(l.Tipo), DataDaApi.MesOpcional(l.Competencia), l.Bruto, l.Retencao, l.Recebido,
        l.Saldo, l.Status, l.Processo, l.Protocolo, l.Unidade, l.Situacao,
        l.Etapa is { } etapa ? (EtapaDoRelatorio)Posicao(Etapas, etapa) : null,
        l.Parado, l.Alerta, l.Idade,
        [.. l.Notas.Select(n => new NotaDoRelatorio(n.Numero, DataDaApi.DiaOpcional(n.Data), n.Valor, n.Liquido, n.Aberto))]);

    private static FiltrosDoRelatorio Filtros(FiltrosDto f) => new(
        f.Contrato,
        f.Obra,
        DataDaApi.MesOpcional(f.De),
        DataDaApi.MesOpcional(f.Ate),
        f.Tipo is { } tipo ? Tipo(tipo) : null,
        f.Etapa is { } etapa ? (EtapaDoRelatorio)Posicao(Etapas, etapa) : null,
        f.Condicao is { } condicao ? (CondicaoDoRelatorio)Posicao(Condicoes, condicao) : null,
        f.Indicador is { } indicador ? (IndicadorDoRelatorio)Posicao(Indicadores, indicador) : null);

    private static TipoDeMedicao Tipo(string texto) => (TipoDeMedicao)Posicao(Tipos, texto);

    private static int Posicao(string[] textos, string texto) =>
        Array.IndexOf(textos, texto) is var i and >= 0 ? i : throw new FormatException("Valor desconhecido no relatório.");
}
