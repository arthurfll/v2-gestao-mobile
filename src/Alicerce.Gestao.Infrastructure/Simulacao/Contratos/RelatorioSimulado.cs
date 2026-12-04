using System.Globalization;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Relatorio;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Relatorio;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Contratos;

/// <summary>
/// Faz o papel da rota do relatório sobre o mesmo a receber inventado: classifica, filtra, agrupa e soma como
/// backend/app/relatorio_medicoes.py. No app de verdade nada disso é calculado no aparelho.
/// </summary>
public sealed class RelatorioSimulado(AcompanhamentoSimulado acompanhamento, SessaoAtual sessao, TimeProvider relogio)
    : ILeitorDoRelatorioDeMedicoes
{
    private sealed record Item(LinhaDoRelatorio Linha, int Contrato, int Obra);

    public async Task<Resultado<RelatorioDeMedicoes>> ObterAsync(FiltrosDoRelatorio filtros, CancellationToken cancelamento)
    {
        var dados = await acompanhamento.ObterAsync(cancelamento);
        return dados.Sucesso
            ? await sessao.Responder(Telas.AReceber, () => Montar(dados.Valor, filtros), cancelamento)
            : Resultado<RelatorioDeMedicoes>.Erro(dados.Falha!);
    }

    private RelatorioDeMedicoes Montar(DadosDoAcompanhamento dados, FiltrosDoRelatorio f)
    {
        var universo = Universo(dados);
        var opcoes = new OpcoesDoRelatorio(
            [.. universo.Select(i => new ContratoDoFiltro(i.Contrato, i.Linha.Contrato)).Distinct().OrderBy(c => c.Nome)],
            [.. universo.Select(i => new ObraDoFiltro(i.Obra, i.Linha.Obra, i.Contrato)).Distinct().OrderBy(o => o.Nome)],
            [.. universo.Select(i => i.Linha.Competencia!.Value).Distinct().Order()]);
        List<Item> recorte = [.. universo.Where(i => NoRecorte(i, f))];
        List<Item> visiveis = [.. recorte.Where(i => NoIndicador(i.Linha, f.Indicador))];

        decimal Soma(IndicadorDoRelatorio? indicador) =>
            recorte.Where(i => NoIndicador(i.Linha, indicador)).Sum(i => i.Linha.Saldo);

        return new(
            relogio.GetUtcNow(),
            dados.ErpLidoEm,
            "gold.vw_PrevisaoRecebimento.PendenteLiquido",
            f,
            opcoes,
            new(
                Soma(null), Soma(IndicadorDoRelatorio.Medicao), Soma(IndicadorDoRelatorio.Reajuste),
                Soma(IndicadorDoRelatorio.SemProtocolo), Soma(IndicadorDoRelatorio.Parado), recorte.Count),
            new(
                visiveis.Count, visiveis.Sum(i => i.Linha.Saldo), visiveis.Sum(i => i.Linha.Bruto),
                visiveis.Sum(i => i.Linha.Retencao ?? 0), visiveis.Count(i => i.Linha.Retencao is null),
                visiveis.Sum(i => i.Linha.Recebido)),
            Agrupar(visiveis, universo));
    }

    private static bool NoRecorte(Item i, FiltrosDoRelatorio f) =>
        (f.Contrato is null || i.Contrato == f.Contrato)
        && (f.Obra is null || i.Obra == f.Obra)
        && (f.De is null || i.Linha.Competencia >= f.De)
        && (f.Ate is null || i.Linha.Competencia <= f.Ate)
        && (f.Tipo is null || i.Linha.Tipo == f.Tipo)
        && (f.Etapa is null || i.Linha.Etapa == f.Etapa)
        && (f.Condicao != CondicaoDoRelatorio.SemNfs || (i.Linha.Tipo == TipoDeMedicao.Medicao && i.Linha.Notas.Count == 0))
        && (f.Condicao != CondicaoDoRelatorio.Parado || i.Linha.Parado);

    private static bool NoIndicador(LinhaDoRelatorio linha, IndicadorDoRelatorio? indicador) => indicador switch
    {
        IndicadorDoRelatorio.SemProtocolo => linha.Etapa == EtapaDoRelatorio.Empresa,
        IndicadorDoRelatorio.Parado => linha.Parado,
        IndicadorDoRelatorio.Medicao => linha.Tipo == TipoDeMedicao.Medicao,
        IndicadorDoRelatorio.Reajuste => linha.Tipo == TipoDeMedicao.Reajuste,
        _ => true,
    };

    private List<Item> Universo(DadosDoAcompanhamento dados)
    {
        var analise = new AnaliseDoAcompanhamento(dados);
        var carteira = CarteiraInventada.Gerar(FusoDaEmpresa.Hoje(relogio), sessao.Usuario!.Escopo);
        var obras = new ModeloDeContratos(carteira).Medicoes.ToDictionary(m => m.Dados.Id, m => m.Obra);
        return [.. analise.Linhas.Select(l =>
        {
            // Reajuste herda a etapa e o atraso do processo inteiro.
            var processo = analise.ProcessoDa(l.Dados.Id);
            var nivel = processo?.Nivel ?? l.Nivel;
            var d = l.Dados;
            var linha = new LinhaDoRelatorio(
                d.Id, d.Contrato, d.Obra, d.Bm, d.Tipo, new DateOnly(d.Competencia.Year, d.Competencia.Month, 1), d.Bruto,
                d.Id % 4 == 0 ? null : Math.Round(d.Bruto * 0.065m, 2), d.Recebido, d.AReceber, d.Status, d.Processo,
                d.Protocolo, d.Unidade, d.Situacao, Etapa(processo?.Etapa ?? l.Etapa), nivel == 2, nivel >= 1,
                l.NaEmpresa ? $"Medida há {l.Dias} dias" : l.SemData ? "sem data de andamento" : $"{l.Dias} dias sem andamento",
                [.. AcompanhamentoSimulado.Notas(carteira, d.Id)
                    .Select(n => new NotaDoRelatorio(n.Numero, n.Data, n.Valor, n.Liquido, n.Aberto))]);
            return new Item(linha, obras[d.Id].Contrato, obras[d.Id].Id);
        })];
    }

    private static EtapaDoRelatorio Etapa(EtapaDaEsteira etapa) => etapa switch
    {
        EtapaDaEsteira.EmAnalise => EtapaDoRelatorio.Analise,
        EtapaDaEsteira.AguardandoEmpenho => EtapaDoRelatorio.Empenho,
        EtapaDaEsteira.AguardandoPagamento => EtapaDoRelatorio.Pagamento,
        _ => EtapaDoRelatorio.Empresa,
    };

    private static IReadOnlyList<GrupoDoRelatorio> Agrupar(List<Item> visiveis, List<Item> universo) =>
        [.. visiveis
            .GroupBy(i => i.Linha.Tipo == TipoDeMedicao.Medicao ? $"MEDICAO:{i.Contrato}:{i.Obra}"
                : i.Linha.Protocolo is { Length: > 0 } nup ? $"REAJUSTE:{i.Contrato}:NUP:{nup}"
                : $"REAJUSTE:{i.Contrato}:OBRA:{i.Obra}")
            .Select(g =>
            {
                var primeira = g.First();
                var l = primeira.Linha;
                var nup = l.Tipo == TipoDeMedicao.Reajuste && l.Protocolo is { Length: > 0 } p ? p : null;
                var rotulo = l.Tipo == TipoDeMedicao.Medicao ? $"{l.Contrato} › {l.Obra}"
                    : nup is not null ? $"{l.Contrato} › Reajuste · NUP {nup}"
                    : $"{l.Contrato} › Reajuste · sem NUP · {l.Obra}";
                List<BmDoNup> bms = nup is null ? [] : [.. universo
                    .Where(i => i.Linha.Tipo == TipoDeMedicao.Reajuste && i.Linha.Protocolo == nup && i.Contrato == primeira.Contrato)
                    .OrderBy(i => i.Linha.Competencia).ThenBy(i => i.Linha.Bm)
                    .Select(i => new BmDoNup(i.Linha.Id, i.Linha.Bm, i.Linha.Obra, i.Linha.Saldo))];
                return new GrupoDoRelatorio(
                    g.Key, rotulo, nup, g.Sum(i => i.Linha.Saldo), nup is null ? null : bms.Sum(b => b.Saldo), bms,
                    [.. g.Select(i => i.Linha).OrderBy(x => x.Competencia).ThenBy(x => x.Bm ?? int.MaxValue)]);
            })
            .OrderBy(g => g.Rotulo, StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: true))];
}
