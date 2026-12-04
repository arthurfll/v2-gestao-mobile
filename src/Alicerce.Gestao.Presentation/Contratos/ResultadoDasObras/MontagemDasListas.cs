using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>As visões de obras em execução e finalizadas (<c>macroObras</c> e <c>macroFinal</c>).</summary>
/// <param name="abrir">Cria o comando que abre o detalhamento de um contrato.</param>
internal sealed class MontagemDasListas(RecorteDoResultado recorte, Func<int, ICommand> abrir)
{
    private const string RotuloDaAcao = "Ver todo o detalhamento";

    private readonly NomesDaAnalise _nomes = NomesDaAnalise.De(recorte.Tipo);

    private ModeloDoResultado Modelo => recorte.Modelo;

    private bool Eco => recorte.Economica;

    public (QuadroDoResultado Quadro, PainelDeObras Painel) EmExecucao()
    {
        var semLancamento = new List<string>();
        var linhas = recorte.EmExecucao(recorte.NoPeriodo, semLancamento);
        var anterior = recorte.PeriodoAnterior;
        var antes = anterior is null ? [] : recorte.EmExecucao(anterior);
        var escritorio = recorte.Escritorio(recorte.NoPeriodo);

        var receita = linhas.Sum(o => o.Receita);
        var custo = linhas.Sum(o => o.Custos.Total);
        var baseTotal = linhas.Sum(o => o.Base.BaseDoPercentual);
        var bloqueada = linhas.Any(o => o.Bloqueada);
        var margem = Sobre(receita - custo, baseTotal);

        // O cartão das ativas desconta só a parte proporcional delas, a mesma regra das linhas.
        var depois = Sobre(receita - custo - escritorio.ParteDe(receita), baseTotal);
        var receitaAntes = antes.Sum(o => o.Receita);
        var margemAntes = Sobre(receitaAntes - antes.Sum(o => o.Custos.Total), antes.Sum(o => o.Base.BaseDoPercentual));
        var bloqueadaAntes = antes.Any(o => o.Bloqueada);
        var comReceita = linhas.Count(o => o.Receita > 0);
        var soGasto = linhas.Count - comReceita;
        var noVermelho = linhas.Where(o => o.Resultado < 0).ToList();
        var anoAnterior = Modelo.Ano - 1;

        var ativos = recorte.Ativos.Select(k => k.Id).ToHashSet();
        var estoque = ResumoDoEstoque.De(Modelo.Dados.Estoque, ativos.Contains);
        var reajustes = ativos.SelectMany(k => Modelo.Medicoes(k, recorte.NoPeriodo)).Where(m => m.Reajuste).ToList();

        IndicadorViewModel[] indicadores =
        [
            Indicadores.Criar(
                $"{_nomes.Receita} · obras em execução",
                TextoDoResultado.Mi(receita),
                $"{comReceita} obras com {_nomes.ReceitaNoTexto}" + (soGasto > 0 ? $" + {soGasto} só com gasto" : string.Empty)
                    + (receitaAntes != 0 ? $" · {anoAnterior}: {TextoDoResultado.Mi(receitaAntes)}" : string.Empty)),
            Indicadores.Criar(
                "Margem das obras",
                TextoDoResultado.Pct(margem, bloqueada),
                TextoDoResultado.Mi(receita - custo)
                    + (receitaAntes != 0 ? $" · {anoAnterior} (mesmas obras): {TextoDoResultado.Pct(margemAntes, bloqueadaAntes)}" : string.Empty),
                TomDaMargem(margem, bloqueada),
                $"{_nomes.Receita} {Texto.Reais(receita)} − {_nomes.CustoNoTexto} {Texto.Reais(custo)} dividido pela base do período ({TextoDoResultado.Mi(baseTotal)})"
                    + (Eco ? " — inclui aluguel de equipamento próprio e imposto estimado no mês da medição." : ".")),
            Modelo.VeEscritorio
                ? Indicadores.Criar(
                    "Depois da parte do escritório",
                    TextoDoResultado.Pct(depois, bloqueada),
                    $"escritório e Matriz = {TextoDoResultado.Pct(escritorio.Taxa)} do {_nomes.ReceitaNoTexto}",
                    TomDaMargem(depois, bloqueada),
                    "Custo do Escritório Central e da Matriz (sem guias de imposto e sem retirada de sócios) dividido entre as obras pelo que cada uma "
                        + (Eco ? "mediu." : "recebeu."))
                : Indicadores.Criar("Depois da parte do escritório", "—", "disponível para quem vê todas as obras"),
            Estoque(estoque),
            Indicadores.Criar(
                "Reajustes",
                TextoDoResultado.Mi(reajustes.Sum(m => m.Valor)),
                $"{reajustes.Count} medição(ões) de reajuste no período · recebidos ou pendentes",
                explicacao: "Valor Alicerce de todas as medições de reajuste do período (pagas ou ainda pendentes), não só o que já foi recebido."),
        ];

        var vermelhas = noVermelho.Select(o => Texto.Apelido(o.Contrato.Nome) + (o.Receita > 0
            ? " " + TextoDoResultado.Pct(o.Margem, o.Bloqueada)
            : $" (gastou {TextoDoResultado.Mi(o.Custos.Total)} sem medir)"));
        var manchete = $"{_nomes.Tipo} · margem das obras em execução {TextoDoResultado.Pct(margem, bloqueada)}"
            + (noVermelho.Count > 0 ? $" · no vermelho: {string.Join(", ", vermelhas)}" : string.Empty);

        // A maior barra ignora as obras bloqueadas: o bloqueio não influencia largura nem direção.
        var escala = linhas.Where(o => !o.Bloqueada && o.Margem is not null)
            .Select(o => Math.Min(1, Math.Abs(o.Margem!.Value))).Append(0.6m).Max();

        var total = new ItemDeContratos
        {
            Chave = "total",
            Titulo = "Obras em execução",
            Subtitulo = $"{_nomes.Receita} {TextoDoResultado.Mi(receita)} · {_nomes.CustoNoTexto} {TextoDoResultado.Mi(custo)}",
            Complemento = $"depois do escritório {(Modelo.VeEscritorio ? TextoDoResultado.Pct(depois, bloqueada) : "—")}"
                + (Eco ? $" · equip. próprio {TextoDoResultado.Mi(linhas.Sum(o => o.Custos.Proprio))}" : string.Empty),
            Valor = TextoDoResultado.Pct(margem, bloqueada),
            NotaDoValor = TextoDoResultado.Mi(receita - custo),
        };
        var nota = (Eco
            ? $"Impostos: o retido na nota (ISS, INSS e IR, pela regra de cada obra) + o pós-faturamento de {ModeloDoResultado.TextoDoPosFaturamento} do medido (PIS 0,65% + COFINS 3% + IRPJ 2% − IR retido 1,2% + CSLL 1,08%); quando os impostos da nota são lançados no ERP e passam do estimado, vale o lançado. "
            : string.Empty)
            + (semLancamento.Count > 0 ? $"Sem nenhum lançamento: {string.Join(", ", semLancamento)}." : string.Empty);

        return (
            new(manchete, indicadores),
            new(
                $"Resultado por obra · {noVermelho.Count} de {linhas.Count} no vermelho",
                "Só contratos com situação \"Ativa\" (Lançamentos › Contratos) · pior primeiro · ⚠ = dado a conferir · toque na obra para ver a composição",
                [.. linhas.Select(o => Item(o, escala))],
                total,
                nota));
    }

    public (QuadroDoResultado Quadro, PainelDeObras Painel) Finalizadas()
    {
        var obras = recorte.Finalizadas();
        var receita = obras.Sum(o => o.Linha.Receita);
        var custo = obras.Sum(o => o.Linha.Custos.Total);
        var aReceber = obras.Sum(o => o.AReceber);
        var comSaldo = obras.Count(o => o.AReceber > 1000);
        var bloqueada = obras.Any(o => o.Linha.Bloqueada);
        var margem = Sobre(receita - custo, obras.Sum(o => o.Linha.Base.BaseDoPercentual));
        var noVermelho = obras.Count(o => o.Linha.Resultado < 0);
        var pior = obras.OrderBy(o => o.Linha.Resultado).Select(o => o.Linha).FirstOrDefault();
        var antigas = obras
            .SelectMany(o => Modelo.TodasAsMedicoes(o.Linha.Contrato.Id))
            .Where(m => m.AReceber > 0 && ModeloDoResultado.MesesEntre(m.Mes, Modelo.UltimoMes) >= 3)
            .Sum(m => m.AReceber);

        IndicadorViewModel[] indicadores =
        [
            Indicadores.Criar($"{_nomes.Receita} · obras finalizadas", TextoDoResultado.Mi(receita), $"{obras.Count} obras no período"),
            Indicadores.Criar(
                "Margem das finalizadas", TextoDoResultado.Pct(margem, bloqueada), TextoDoResultado.Mi(receita - custo),
                bloqueada ? Tom.Aviso : receita - custo < 0 ? Tom.Alerta : Tom.Normal),
            Eco
                ? Indicadores.Criar(
                    $"{_nomes.Custo} · obras finalizadas", TextoDoResultado.Mi(custo),
                    receita > 0 ? $"{TextoDoResultado.Pct(custo / receita)} do medido" : string.Empty)
                : Indicadores.Criar(
                    "Ainda a receber", TextoDoResultado.Mi(aReceber), $"{comSaldo} obras com saldo a receber",
                    aReceber > 0 ? Tom.Aviso : Tom.Normal),
            Indicadores.Criar("Obras no vermelho", $"{noVermelho} de {obras.Count}", string.Empty),
            Eco
                ? Indicadores.Criar(
                    "Pior resultado", pior is null ? "—" : TextoDoResultado.Mi(pior.Resultado), pior?.Contrato.Nome ?? string.Empty,
                    pior?.Resultado < 0 ? Tom.Alerta : Tom.Normal)
                : Indicadores.Criar("Sem receber há mais de 90 dias", TextoDoResultado.Mi(antigas), "medições antigas ainda não pagas"),
        ];

        var manchete = $"{_nomes.Tipo} · obras finalizadas: resultado {TextoDoResultado.Mi(receita - custo)}"
            + (!Eco && aReceber != 0 ? $" · ainda falta receber {TextoDoResultado.Mi(aReceber)}" : string.Empty);
        var total = new ItemDeContratos
        {
            Chave = "total",
            Titulo = "Obras finalizadas",
            Subtitulo = $"{_nomes.Receita} {TextoDoResultado.Mi(receita)} · {_nomes.CustoNoTexto} {TextoDoResultado.Mi(custo)}",
            Complemento = Eco ? string.Empty : $"a receber hoje {TextoDoResultado.Mi(aReceber)}",
            Valor = TextoDoResultado.Pct(margem, bloqueada),
            NotaDoValor = TextoDoResultado.Mi(receita - custo),
        };

        return (
            new(manchete, indicadores),
            new(
                Eco ? $"Obras finalizadas · {noVermelho} no vermelho" : $"Obras finalizadas · {comSaldo} ainda com valores a receber",
                "Contratos com situação \"Finalizada\" ou \"Suspensa\" · o que ainda falta receber continua na Tesouraria e em Medições a receber · toque para ver a composição",
                [.. obras.Select(o => Finalizada(o.Linha, o.AReceber))],
                total,
                string.Empty));
    }

    private static decimal? Sobre(decimal resultado, decimal baseDoPercentual) =>
        baseDoPercentual > 0 ? resultado / baseDoPercentual : null;

    private static Tom TomDaMargem(decimal? margem, bool bloqueada) =>
        bloqueada ? Tom.Aviso : margem < 0 ? Tom.Alerta : Tom.Normal;

    private static IndicadorViewModel Estoque(ResumoDoEstoque estoque)
    {
        var contexto = "sem obras ativas no escopo";
        if (estoque.Obras > 0)
        {
            var competencias = estoque.Competencias;
            contexto = $"{estoque.Obras} obras ativas"
                + (competencias.Count == 0
                    ? " · nenhum lançamento"
                    : $" · último lançamento {Texto.Mes(competencias[^1])}"
                        + (competencias.Count > 1 ? $" (de {Texto.Mes(competencias[0])} a {Texto.Mes(competencias[^1])})" : string.Empty))
                + (estoque.SemLancamento > 0 ? $" · {estoque.SemLancamento} sem lançamento" : string.Empty);
        }

        return Indicadores.Criar(
            "Estoque de obras", TextoDoResultado.Mi(estoque.Total), contexto,
            explicacao: estoque.Obras > 0
                ? "Último estoque lançado de cada obra dos contratos ativos e visíveis. Zero lançado é diferente de obra sem lançamento."
                : null);
    }

    private ItemDeContratos Item(LinhaDaObra o, decimal escala)
    {
        var alertas = o.Avisos.Where(a => a.Gravidade > 0).ToList();
        var informacoes = o.Avisos.Where(a => a.Gravidade == 0).ToList();
        Etiqueta[] etiquetas = alertas.Count > 0
            ?
            [
                new(
                    "⚠ " + (o.Confiavel ? alertas[0].Rotulo : "margem não confiável") + (alertas.Count > 1 ? $" +{alertas.Count - 1}" : string.Empty),
                    o.Confiavel ? CoresDoResultado.AlertaBg : CoresDoResultado.GraveBg,
                    o.Confiavel ? CoresDoResultado.Alerta : CoresDoResultado.Grave),
            ]
            : informacoes.Count > 0
                ? [new(informacoes[0].Rotulo, CoresDoResultado.Informacao, CoresDoResultado.TextoDeInformacao)]
                : [];

        var linhas = new List<LinhaDeDetalhe> { new(_nomes.Receita, Texto.Reais(o.Receita)) };
        linhas.AddRange(CategoriaDeGasto.Todas.Where(c => o.Custos[c.Chave] != 0).Select(c => new LinhaDeDetalhe(
            c.Nome + (c.Chave == CategoriaDeGasto.Impostos && Eco ? " (estimado)" : string.Empty),
            Texto.Reais(o.Custos[c.Chave]),
            CoresDoResultado.Da(c.Chave))));
        linhas.Add(new("Resultado da obra", Texto.Reais(o.Resultado)));
        if (o.MargemDosUltimos3 is not null)
        {
            linhas.Add(new("Margem dos últimos 3 meses", TextoDoResultado.Pct(o.MargemDosUltimos3, o.BaseDosUltimos3.Bloqueada)));
        }

        var notas = new List<string>();
        if (o.Bloqueada)
        {
            notas.Add("⚠ a conferir: " + string.Join(" · ", o.Base.Motivos));
        }

        notas.AddRange(o.Avisos.Select(a => (a.Gravidade > 0 ? "⚠ " : "ℹ ") + a.Texto));
        if (o.BaseDosUltimos3.Bloqueada)
        {
            notas.Add("⚠ últimos 3 meses a conferir: " + string.Join(" · ", o.BaseDosUltimos3.Motivos));
        }

        notas.Add($"Lançamentos de {Texto.Mes(Modelo.InicioDaObra(o.Contrato.Id) ?? ModeloDoResultado.Inicio)} a {Texto.Mes(Modelo.UltimoMes)}.");

        return new()
        {
            Chave = $"obra{o.Contrato.Id}",
            Titulo = Texto.Apelido(o.Contrato.Nome),
            Subtitulo = $"{_nomes.Receita} {TextoDoResultado.Mi(o.Receita)} · {_nomes.CustoNoTexto} {TextoDoResultado.Mi(o.Custos.Total)}",
            Complemento = $"Executado {Executado(o.Executado)} · últimos 3 meses {Tendencia(o)} · depois do escritório {TextoDoResultado.Pct(o.MargemDepoisDoEscritorio, o.Bloqueada)}"
                + (Eco ? $" · equip. próprio {TextoDoResultado.Mi(o.Custos.Proprio)}" : string.Empty),
            Valor = o.Bloqueada ? TextoDoResultado.AConferir : o.Receita > 0 ? TextoDoResultado.Pct(o.Margem) : "sem " + _nomes.ReceitaNoTexto,
            NotaDoValor = TextoDoResultado.Mi(o.Resultado),
            Alerta = o.Resultado < 0,
            Barra = BarraDaMargem(o, escala),
            Etiquetas = etiquetas,
            Detalhe = new(o.Contrato.Nome, linhas, string.Join('\n', notas)),
            RotuloDaAcao = RotuloDaAcao,
            Acao = abrir(o.Contrato.Id),
        };
    }

    private static string Executado(decimal? executado) =>
        executado is not { } x ? "sem valor" : TextoDoResultado.Pct(x) + (x > 1.005m ? " ⚠" : string.Empty);

    private static string Tendencia(LinhaDaObra o) => o.Tendencia switch
    {
        SituacaoDaTendencia.AConferir => TextoDoResultado.AConferir,
        SituacaoDaTendencia.SemDados => "—",
        SituacaoDaTendencia.Melhorando => TextoDoResultado.Pct(o.MargemDosUltimos3) + " ▲",
        SituacaoDaTendencia.Piorando => TextoDoResultado.Pct(o.MargemDosUltimos3) + " ▼",
        _ => TextoDoResultado.Pct(o.MargemDosUltimos3) + " ▶",
    };

    // Barra a partir do meio: ganho para a direita, perda para a esquerda. Indisponível não desenha barra nenhuma.
    private static IReadOnlyList<Segmento> BarraDaMargem(LinhaDaObra o, decimal escala)
    {
        if (o.Bloqueada || o.Margem is not { } margem)
        {
            return [];
        }

        var largura = Math.Min(1, Math.Abs(margem)) / escala * 0.5m;
        var cor = margem >= 0 ? CoresDoResultado.Positivo : CoresDoResultado.Critico;
        var antes = margem >= 0 ? 0.5m : 0.5m - largura;
        return
        [
            new(antes, CoresDoResultado.Nada),
            new(largura, cor, !o.Confiavel),
            new(1 - antes - largura, CoresDoResultado.Nada),
        ];
    }

    private ItemDeContratos Finalizada(LinhaDaObra o, decimal aReceber)
    {
        var ultima = Modelo.UltimaMedicao(o.Contrato.Id);
        var linhas = new List<LinhaDeDetalhe>
        {
            new(_nomes.Receita, Texto.Reais(o.Receita)),
            new(_nomes.Custo, Texto.Reais(o.Custos.Total)),
            new("Resultado", Texto.Reais(o.Resultado)),
        };
        if (!Eco)
        {
            linhas.Add(new("A receber hoje", Texto.Reais(aReceber)));
        }

        return new()
        {
            Chave = $"obra{o.Contrato.Id}",
            Titulo = o.Contrato.Nome,
            Subtitulo = (o.Contrato.Situacao == "FINALIZADA" ? "finalizada" : "suspensa")
                + " · última medição " + (ultima is { } mes ? Texto.Mes(mes) : "—"),
            Complemento = $"{_nomes.Receita} {TextoDoResultado.Mi(o.Receita)} · {_nomes.CustoNoTexto} {TextoDoResultado.Mi(o.Custos.Total)}",
            Valor = o.Bloqueada ? TextoDoResultado.AConferir : o.Receita > 0 ? TextoDoResultado.Pct(o.Margem) : "—",
            NotaDoValor = TextoDoResultado.Mi(o.Resultado),
            Alerta = o.Resultado < 0,
            Etiquetas = !Eco && aReceber > 1000
                ? [new($"a receber hoje {TextoDoResultado.Mi(aReceber)}", CoresDoResultado.AlertaBg, CoresDoResultado.Alerta)]
                : [],
            Detalhe = new(o.Contrato.Nome, linhas, o.Bloqueada ? "⚠ a conferir: " + string.Join(" · ", o.Base.Motivos) : null),
            RotuloDaAcao = RotuloDaAcao,
            Acao = abrir(o.Contrato.Id),
        };
    }
}
