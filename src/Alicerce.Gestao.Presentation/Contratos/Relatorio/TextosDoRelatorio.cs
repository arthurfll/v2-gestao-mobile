using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Relatorio;

namespace Alicerce.Gestao.Presentation.Contratos.Relatorio;

/// <summary>
/// Os textos do relatório (frontend/src/paginas/relatorio-medicoes/desenho.ts). Nenhum dinheiro é somado aqui:
/// todo total vem da resposta, como o servidor calculou.
/// </summary>
public static class TextosDoRelatorio
{
    private const string Ausente = "—";

    public static string Mes(DateOnly? mes) => mes is { } m ? Texto.Mes(m) : Ausente;

    public static string Data(DateOnly? data) => data is { } d ? Formato.Data(d) : Ausente;

    public static string DataHora(DateTimeOffset instante) =>
        FusoDaEmpresa.Converter(instante).ToString("dd'/'MM'/'yyyy', 'HH':'mm", CultureInfo.InvariantCulture);

    public static string Linhas(int quantidade) => TextosDeContratos.Plural(quantidade, "linha", "linhas");

    /// <summary>Sem indicador é o total do recorte; com ele, o saldo da lista (os dois do servidor).</summary>
    public static (string Valor, string Contexto) Destaque(RelatorioDeMedicoes r) => r.Filtros.Indicador is null
        ? (Formato.Reais(r.Totais.Total), $"Total do recorte: {Linhas(r.Totais.Quantidade)}")
        : (Formato.Reais(r.Lista.Saldo),
            $"Saldo da lista filtrada · {Linhas(r.Lista.Quantidade)} de {Linhas(r.Totais.Quantidade)}");

    public static string TituloDaLista(IndicadorDoRelatorio? indicador) => indicador switch
    {
        IndicadorDoRelatorio.SemProtocolo => "Na empresa · sem protocolo",
        IndicadorDoRelatorio.Parado => "Sem andamento há mais de 60 dias",
        IndicadorDoRelatorio.Medicao => "Medições pendentes",
        IndicadorDoRelatorio.Reajuste => "Reajustes pendentes",
        _ => "Pendências por BM",
    };

    public static (string Rotulo, string Legenda) Cartao(IndicadorDoRelatorio indicador) => indicador switch
    {
        IndicadorDoRelatorio.SemProtocolo => ("Sem protocolo", "Recorte do processo; não da NFS"),
        IndicadorDoRelatorio.Parado => ("Sem andamento há +60 dias", "Data do processo, quando informada"),
        IndicadorDoRelatorio.Medicao => ("Medições", "Saldo oficial por BM"),
        _ => ("Reajustes", "Processos próprios, agrupados no detalhe"),
    };

    public static string Tipo(TipoDeMedicao tipo) => tipo == TipoDeMedicao.Medicao ? "Medições" : "Reajustes";

    public static string Etapa(EtapaDoRelatorio etapa) => etapa switch
    {
        EtapaDoRelatorio.Empresa => "Na empresa",
        EtapaDoRelatorio.Analise => "Em análise",
        EtapaDoRelatorio.Empenho => "Aguardando empenho",
        _ => "Aguardando pagamento",
    };

    public static string Condicao(CondicaoDoRelatorio condicao) => condicao == CondicaoDoRelatorio.SemNfs
        ? "Medições sem NFS · informativo"
        : "Sem andamento há +60 dias";

    private static string Indicador(IndicadorDoRelatorio indicador) => indicador switch
    {
        IndicadorDoRelatorio.SemProtocolo => "Na empresa · sem protocolo",
        IndicadorDoRelatorio.Parado => "+60 dias",
        IndicadorDoRelatorio.Medicao => "Medições",
        _ => "Reajustes",
    };

    /// <summary>Os filtros aplicados, sempre com nomes; a competência aparece mesmo sem filtro.</summary>
    public static IReadOnlyList<string> Chips(FiltrosDoRelatorio f, OpcoesDoRelatorio opcoes)
    {
        const string Indisponivel = "Seleção indisponível";
        List<string> chips = [];
        if (f.Contrato is { } contrato)
        {
            chips.Add(opcoes.Contratos.FirstOrDefault(c => c.Id == contrato)?.Nome ?? Indisponivel);
        }

        if (f.Obra is { } obra)
        {
            chips.Add(opcoes.Obras.FirstOrDefault(o => o.Id == obra)?.Nome ?? Indisponivel);
        }

        chips.Add((f.De, f.Ate) switch
        {
            (null, null) => "Todas as competências",
            ({ } de, null) => $"Desde {Texto.Mes(de)}",
            (null, { } ate) => $"Até {Texto.Mes(ate)}",
            ({ } de, { } ate) => $"{Texto.Mes(de)}–{Texto.Mes(ate)}",
        });
        if (f.Tipo is { } tipo)
        {
            chips.Add(Tipo(tipo));
        }

        if (f.Etapa is { } etapa)
        {
            chips.Add(Etapa(etapa));
        }

        if (f.Condicao is { } condicao)
        {
            chips.Add(Condicao(condicao));
        }

        if (f.Indicador is { } indicador)
        {
            chips.Add(Indicador(indicador));
        }

        return chips;
    }

    /// <summary>Status e, na segunda linha, etapa ou processo e o NUP, sem inventar valores.</summary>
    public static (string Status, string Detalhe) Status(LinhaDoRelatorio linha)
    {
        var status = string.IsNullOrWhiteSpace(linha.Status) ? "Status não informado" : linha.Status;
        var processo = linha.Etapa == EtapaDoRelatorio.Empresa ? "Na empresa · sem protocolo"
            : string.IsNullOrWhiteSpace(linha.Processo) ? "Processo não informado"
            : linha.Processo;
        return (status, string.IsNullOrEmpty(linha.Protocolo) ? processo : $"{processo} · NUP {linha.Protocolo}");
    }

    /// <summary>O texto da idade vem pronto do servidor.</summary>
    public static string Idade(LinhaDoRelatorio linha) => string.IsNullOrWhiteSpace(linha.Idade) ? Ausente : linha.Idade;

    public static string Retencao(decimal? valor) => valor is { } v ? Formato.Reais(v) : "Não informada";

    public static string NotasDoCartao(LinhaDoRelatorio linha) => linha.Notas.Count > 0
        ? string.Join(", ", linha.Notas.Select(n => n.Numero ?? Ausente))
        : linha.Tipo == TipoDeMedicao.Medicao ? "Não · informativo" : "— (reajuste)";

    public static string Rodape(ResumoDaLista lista)
    {
        var retencao = Formato.Reais(lista.RetencaoInformada)
            + (lista.SemRetencaoInformada > 0 ? $" · {lista.SemRetencaoInformada} sem informação" : string.Empty);
        return $"Bruto {Formato.Reais(lista.Bruto)}\nRetenção {retencao}\n"
            + $"Recebido ERP {Formato.Reais(lista.Recebido)}\nSaldo líquido {Formato.Reais(lista.Saldo)}";
    }
}
