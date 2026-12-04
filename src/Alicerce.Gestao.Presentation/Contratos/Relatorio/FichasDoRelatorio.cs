using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Relatorio;
using Alicerce.Gestao.Presentation.Contratos.AReceber;

namespace Alicerce.Gestao.Presentation.Contratos.Relatorio;

/// <summary>As duas gavetas da web: o BM e "Fonte e regras" (frontend/src/paginas/RelatorioMedicoes.tsx).</summary>
internal static class FichasDoRelatorio
{
    public static FichaDoAcompanhamento DaLinha(GrupoDoRelatorio grupo, LinhaDoRelatorio linha, BlocoDaFicha recebimentos)
    {
        var tipo = linha.Tipo == TipoDeMedicao.Medicao ? "BM" : "Reajuste BM";
        List<BlocoDaFicha> blocos = [];
        if (grupo.Nup is not null)
        {
            blocos.Add(new("BMs do mesmo processo/NUP")
            {
                Texto = string.Join('\n', grupo.BmsDoNup.Select(b => $"BM {Numero(b.Bm)} · {b.Obra} · {Formato.Reais(b.Saldo)}"))
                    + $"\n\nSaldo pendente do NUP (todas as BMs): {Formato.Reais(grupo.SaldoDoNup ?? 0)}",
            });
        }

        var unidade = string.Join(" · ", new[] { linha.Unidade, linha.Situacao }.Where(t => !string.IsNullOrEmpty(t)));
        blocos.Add(new("Processo e andamento")
        {
            Texto = string.Join(
                '\n',
                $"Status: {TextosDoRelatorio.Status(linha).Status}",
                $"Etapa: {(linha.Etapa is { } etapa ? TextosDoRelatorio.Etapa(etapa) : "Não informada")}",
                $"Processo: {linha.Processo ?? "Não informado"}",
                $"NUP: {linha.Protocolo ?? "sem NUP"}",
                $"Unidade/situação: {(unidade.Length > 0 ? unidade : "Não informada")}",
                $"Idade: {TextosDoRelatorio.Idade(linha)}"),
        });
        blocos.Add(new("Notas fiscais ligadas")
        {
            Texto = linha.Notas.Count > 0
                ? string.Join('\n', linha.Notas.Select(n =>
                    $"{n.Numero ?? "—"} · {TextosDoRelatorio.Data(n.Data)} · bruto {Formato.Reais(n.Valor)} · "
                    + $"líquido {Formato.Reais(n.Liquido)} · aberto {Formato.Reais(n.Aberto)}"))
                : linha.Tipo == TipoDeMedicao.Medicao
                    ? "Nenhuma nota ligada a esta medição; isso não comprova atraso de faturamento."
                    : "Não há NFS ligada ao reajuste nesta fonte; não se presume obrigação de faturamento.",
        });
        blocos.Add(recebimentos);

        return new()
        {
            Titulo = $"{linha.Obra} · {tipo} {Numero(linha.Bm)}",
            Subtitulo = $"{linha.Contrato} · {TextosDoRelatorio.Mes(linha.Competencia)} · "
                + (linha.Protocolo is { Length: > 0 } nup ? $"NUP {nup}" : "sem NUP"),
            TituloDasDatas = "Valores",
            Datas =
            [
                new("Bruto", Formato.Reais(linha.Bruto)),
                new("Retenção", TextosDoRelatorio.Retencao(linha.Retencao)),
                new("Recebido ERP", Formato.Reais(linha.Recebido)),
                new("Saldo oficial", Formato.Reais(linha.Saldo)),
            ],
            Blocos = blocos,
            Observacao = "O saldo oficial do processo aparece uma vez; as BMs permanecem identificadas. "
                + "Retenção sem valor informado aparece como “Não informada”; o saldo não é recalculado na tela.",
        };
    }

    public static string Recebimentos(TipoDeMedicao tipo, IReadOnlyList<RecebimentoNoErp> lista) => lista.Count > 0
        ? string.Join('\n', lista.Select(r => $"{Formato.Data(r.Data)} · {Formato.Reais(r.Valor)} · {r.Fonte}"))
        : tipo == TipoDeMedicao.Reajuste
            ? "O ERP ainda não identifica sozinho o pagamento de reajuste."
            : "Nenhum recebimento desta medição no ERP até agora.";

    public static FichaDoAcompanhamento FonteERegras(RelatorioDeMedicoes r) => new()
    {
        Titulo = "Fonte e regras",
        Blocos =
        [
            Regra(
                "Saldo pendente",
                "gold.vw_PrevisaoRecebimento.PendenteLiquido, a mesma base do painel. Não se calcula pela subtração "
                + "simples dos campos exibidos: a view usa a participação líquida da Alicerce, o empenho pago "
                + "proporcional e o recebido líquido do ERP. NFS ligada não é somada novamente."),
            Regra(
                "Saldo oficial e participação",
                "O saldo oficial já considera a participação prevista no contrato e não é bruto menos retenção e recebido."),
            Regra(
                "Etapa do processo — regra reutilizada",
                "A etapa da esteira existente usa StatusProcesso, id_status e a flag protocolada: StatusProcesso contendo "
                + "“empenho” → Aguardando empenho; contendo “pagamento” ou id_status 13/15 → Aguardando pagamento; senão, "
                + "protocolada → Em análise; senão, id_status 2/3/12 → falta protocolar (etapa 2); os demais → preparação "
                + "na empresa (etapa 1). O painel agrupa as etapas 1–2 em “Na empresa”."),
            Regra(
                "Flag “protocolada” e campo NUP",
                "gold.vw_Medicao.Protocolada segue a migração 008: status 13/14/15/17, ou StatusProcesso “Aguardando "
                + "Empenho”, ou obra SOP (Edificações/Rodovias) com Protocolo preenchido. Em obra de prefeitura sem SOP, "
                + "vale só o status. O KPI “Sem protocolo” reproduz o bloco Na empresa (etapas 1–2), não testa apenas NUP "
                + "vazio; o NUP mostrado na linha é um campo separado. Assim, uma medição Fechada pode estar protocolada "
                + "mesmo sem número de NUP."),
            Regra(
                "Idade e andamento — regra reutilizada",
                "Na empresa, a esteira informa dias desde o fim da competência, sem prazo para protocolar. No órgão, usa "
                + "DataUltimaTramitacao ou DataEntregaPrefeitura; sem data fica “sem data” e não entra no +60. Só processo "
                + "no órgão sem andamento há mais de 60 dias é marcado como parado."),
            Regra(
                "Processo da medição — campos existentes",
                "app.Medicao: status, processo, protocolo/NUP, órgão/unidade e data da última tramitação. Recebido ERP e "
                + "vínculo de NFS são informações distintas; ausência de nota ligada não define recebimento. Isso não "
                + "equivale ao protocolo da própria NFS."),
            Regra(
                "Nota fiscal ligada — campos existentes",
                "gold.vw_MedicaoNota: número, data, valor bruto, líquido, saldo aberto e retenção. Protocolo/órgão de "
                + "entrega da NFS não foram confirmados nessa fonte."),
            Regra(
                "Retenção nula",
                "Retenção sem valor informado aparece como “Não informada”; a regra da fonte usa zero na fórmula do saldo "
                + "oficial, sem presumir um valor. O rodapé separa o subtotal conhecido da quantidade sem informação."),
        ],
        Observacao = $"Fonte: {r.Fonte}\nExtraído em: {TextosDoRelatorio.DataHora(r.ExtraidoEm)}\n"
            + $"ERP lido em: {(r.ErpLidoEm is { } erp ? TextosDoRelatorio.DataHora(erp) : "sem registro")}",
    };

    private static BlocoDaFicha Regra(string titulo, string texto) => new(titulo) { Texto = texto };

    private static string Numero(int? bm) => bm?.ToString(CultureInfo.InvariantCulture) ?? "—";
}
