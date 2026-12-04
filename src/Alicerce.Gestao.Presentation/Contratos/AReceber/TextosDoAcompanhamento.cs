using System.Globalization;
using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>Os textos de <c>montar</c> (frontend/src/paginas/acompanhamento/desenho.ts).</summary>
public sealed class TextosDoAcompanhamento(AnaliseDoAcompanhamento analise)
{
    private const string Robo = "Robô SOP";
    private const int Limite = AnaliseDoAcompanhamento.LimiteCritico;
    private static readonly string[] Meses = ["jan", "fev", "mar", "abr", "mai", "jun", "jul", "ago", "set", "out", "nov", "dez"];
    private static readonly string[] Semana = ["dom", "seg", "ter", "qua", "qui", "sex", "sáb"];
    private static readonly string[] Ordem = ["status", "processo", "protocolo", "nova", "paga", "valor"];

    public static Detalhe Premissas { get; } = new(
        "Premissas",
        [],
        string.Join(
            "\n\n",
            "Valores. Tudo em valor líquido (retenção descontada), que é o que entra no caixa.",
            "Recebido. Lido automaticamente do ERP 2x ao dia: pagamentos da SOP no G90 (pelo nº da medição no histórico) e "
            + "recebimentos no Informakon (pelo nº da nota). A nota do Informakon liga à medição pelo nº digitado na medição, "
            + "pelo texto da nota (nº da medição e período) ou, por último, pelo valor. Pagamento parcial reduz o a receber. "
            + "O administrador pode pedir uma releitura do ERP a qualquer hora (↻ Atualizar ERP).",
            "Etapas. Pelo status da medição e pelo processo lido do SIGSOP: \"Aguardando Empenho\" → empenho; \"Aguardando "
            + "Pagamento\", Aguardando Financeiro/Recebimento → pagamento; demais protocoladas → em análise; Aguardando "
            + "Protocolo → falta protocolar; o resto → em preparação.",
            "No órgão. Dias desde o último andamento do processo no SIGSOP (ou da entrega à prefeitura): mais de 30 dias, "
            + "laranja; mais de 60, vermelho. Quando a SOP não informa a data, aparece \"sem data\" e não entra na contagem "
            + "de dias. Na empresa não há prazo — só se mostra há quanto tempo a medição foi feita.",
            "Reajustes. Um quadro só na esteira: o reajuste não passa por empenho/pagamento no SIGSOP, só pelo protocolo no "
            + "Suite CE. Seções: sem protocolo (ainda não pedido) e na SOP (unidade e data da última tramitação no Suite); os "
            + "pagos (conferidos à mão) ficam numa linha. Um cartão por processo (NUP), que pode juntar vários BMs; a cor conta "
            + "os dias desde a última tramitação no Suite. Sem previsão de recebimento: fora da projeção de 30/60 dias. Os "
            + "totais do topo somam medições e reajustes.",
            "Datas. Competência = mês medido. Último andamento na SOP = data da última tramitação lida pelo robô (SIGSOP para "
            + "medições, Suite para reajustes). Última mudança percebida = a última vez que algo mudou no site (robô ou "
            + "pessoa). Última verificação do robô = a última vez que ele consultou o site."));

    private DateOnly Hoje => analise.Dados.Hoje;

    public string Manchete
    {
        get
        {
            var texto = $"{Moeda.Compacto(analise.ValorNaEmpresa)} sem protocolo";
            if (analise.ProcessosNaEmpresa.Count > 0)
            {
                var maior = analise.ProcessosNaEmpresa[0];
                texto += $" ({Moeda.Compacto(maior.Valor)} é o reajuste de {Apelido(maior.Obra)})";
            }

            return analise.ValorParado == 0 ? texto : texto + $" · no órgão, {Moeda.Compacto(analise.ValorParado)} parados +{Limite} dias";
        }
    }

    public string Carimbo
    {
        get
        {
            var d = analise.Dados;
            var texto = d.ErpLidoEm is { } lido
                ? $"Recebimentos do ERP lidos {Formato.DataHora(lido)}"
                : "Recebimentos do ERP ainda não lidos";
            if (d.RoboVistoEm is { } visto)
            {
                var dia = DateOnly.FromDateTime(visto);
                texto += $" · robô SOP {(dia == Hoje ? "hoje" : TextosDeContratos.DiaEMes(dia))} {Hora(visto)}";
            }

            return texto;
        }
    }

    public string TituloDaEsteira
    {
        get
        {
            var texto = $"Onde estão os {Moeda.Compacto(analise.TotalAReceber)} a receber";
            return analise.MaisParadaNoOrgao is { Nivel: > 0 } pior
                ? texto + $" · mais parada no órgão: {Rotulo(pior.Dados)} ({pior.Dias}d)"
                : texto;
        }
    }

    public string TituloDosContratos
    {
        get
        {
            var contratos = analise.PorContrato();
            if (contratos.Count == 0)
            {
                return "Nada a receber por contrato";
            }

            var primeiro = contratos[0];
            var parte = primeiro.Total / analise.Medicoes.Sum(l => l.Valor);
            return $"{Apelido(primeiro.Contrato.Nome)} concentra {Texto.Porcento(parte)} do a receber — "
                + (primeiro.NaEmpresa > primeiro.NoOrgao ? "quase tudo ainda na empresa" : "a maior parte no órgão");
        }
    }

    public string SubtituloDasAtualizacoes
    {
        get
        {
            var eventos = analise.Dados.Eventos;
            var hoje = eventos.Where(e => DateOnly.FromDateTime(e.Quando) == Hoje).Select(e => e.Medicao).Distinct().Count();
            var texto = hoje > 0 ? $"{TextosDeContratos.Plural(hoje, "medição", "medições")} hoje" : "Nada mudou hoje";
            if (eventos.FirstOrDefault(e => e.Autor == Robo) is { } robo)
            {
                var dia = DateOnly.FromDateTime(robo.Quando);
                texto += $" · robô: {(dia == Hoje ? string.Empty : TextosDeContratos.DiaEMes(dia) + " ")}{Hora(robo.Quando)}";
            }

            return texto + " · 14 dias";
        }
    }

    public string SubtituloDosRecebimentos => (analise.Dados.Recebimentos is [var r, ..]
            ? $"Mais recente: {TextosDeContratos.DiaEMes(r.Data)} · {Apelido(r.Obra)} · {Moeda.Compacto(r.Valor)}"
            : "Nenhum recebimento encontrado")
        + " · do ERP, 2x ao dia";

    public string TituloDoMensal
    {
        get
        {
            var antigos = analise.MesesAntigosEmAberto();
            return antigos.Count == 0
                ? $"Tudo o que foi medido há mais de {Limite} dias já foi recebido"
                : $"{Moeda.Compacto(antigos.Sum(m => m.Medido - m.Recebido))} de "
                    + $"{string.Join(", ", antigos.Select(m => Meses[m.Mes.Month - 1]))} ainda não recebidos";
        }
    }

    public string LinhaDosPagos
    {
        get
        {
            var pagos = analise.Pagos();
            return pagos.Count == 0
                ? "Nenhum reajuste pago ainda"
                : $"Pagos: {Moeda.Compacto(pagos.Sum(p => p.Valor))} · {Processos(pagos.Count)} · {pagos.Sum(p => p.Itens.Count)} BMs ›";
        }
    }

    public string ObservacaoDoReajuste =>
        $"O ERP ainda não identifica sozinho o pagamento de reajuste ({analise.Dados.ReajustesPagos} já pagos foram conferidos à "
        + "mão). Reajuste fica fora da projeção de 30/60 dias: não tem previsão de recebimento.";

    public string SubtituloDosPagos
    {
        get
        {
            var pagos = analise.Pagos();
            return $"{pagos.Count} processos · {pagos.Sum(p => p.Itens.Count)} BMs · {Texto.Reais(pagos.Sum(p => p.Valor))} (líquido) · "
                + "conferidos à mão: o ERP ainda não identifica sozinho o pagamento de reajuste";
        }
    }

    private string Verificacao => analise.Dados.RoboVistoEm is { } visto ? Quando(visto) : "ainda não consultou";

    public IReadOnlyList<IndicadorDeContratos> Indicadores()
    {
        var a = analise;
        var naEmpresa = a.MedicoesNaEmpresa;
        var processosNaEmpresa = a.ProcessosNaEmpresa;
        var noOrgao = a.MedicoesNoOrgao;
        var processosNoOrgao = a.ProcessosNoOrgao;
        var paradas = a.MedicoesParadas;
        var processosParados = a.ProcessosParados;
        var faixas = new (string Curto, string Titulo, string Cor, bool Hachurado, List<LinhaAReceber> Linhas)[]
        {
            ("30d", "Protocoladas · até 30 dias", CoresDeContratos.Recebido, false, [.. a.Medicoes.Where(l => l.Dados.Protocolada)]),
            ("60d", "Não protocoladas · até 60 dias", CoresDeContratos.NoOrgao, false, [.. a.Medicoes.Where(l => !l.Dados.Protocolada)]),
            ("reaj.", "Reajustes · sem previsão de recebimento", CoresDeContratos.AReceber, true,
                [.. a.Linhas.Where(l => l.Dados.Tipo == TipoDeMedicao.Reajuste)]),
        };
        var composicao = new List<LinhaDeDetalhe>();
        foreach (var f in faixas.Where(f => f.Linhas.Count > 0))
        {
            composicao.AddRange(Lista(f.Linhas, f.Titulo, f.Cor));
        }

        var semData = a.ValorSemData;
        return
        [
            new(
                "A receber (líquido de retenção)",
                Moeda.Compacto(a.TotalAReceber),
                string.Empty,
                detalhe: new(
                    "A receber",
                    composicao,
                    "Líquido de retenção, já descontado o que o ERP mostra como recebido. Medições e reajustes; o reajuste "
                    + "não tem previsão de recebimento."),
                barra: [.. faixas.Select(f => new Segmento(f.Linhas.Sum(l => l.Valor), f.Cor, f.Hachurado))],
                legendas: [.. faixas.Select(f => new Legenda($"{Sem(f.Linhas.Sum(l => l.Valor))} {f.Curto}", f.Cor))]),
            new(
                "Sem protocolo",
                Moeda.Compacto(a.ValorNaEmpresa),
                $"{Sem(naEmpresa.Sum(l => l.Valor))} med. · {Sem(processosNaEmpresa.Sum(p => p.Valor))} reaj."
                    + (processosNaEmpresa.Count == 1 ? " " + Apelido(processosNaEmpresa[0].Obra) : string.Empty),
                a.ValorNaEmpresa > 0 ? Tom.Alerta : Tom.Normal,
                new("Sem protocolo",
                [
                    .. Lista(naEmpresa, "Medições na empresa", CoresDeContratos.NaEmpresa),
                    .. ListaDeProcessos(processosNaEmpresa, "Reajustes sem protocolo"),
                ])),
            new(
                "No órgão (SOP / prefeitura)",
                Moeda.Compacto(a.ValorNoOrgao),
                $"{Sem(noOrgao.Sum(l => l.Valor))} med. · {Sem(processosNoOrgao.Sum(p => p.Valor))} reaj.",
                detalhe: new("No órgão",
                [
                    .. Lista(noOrgao, "Medições no órgão", CoresDeContratos.Recebido),
                    .. ListaDeProcessos(processosNoOrgao, "Reajustes no órgão"),
                ])),
            new(
                $"Sem movimento há +{Limite} dias",
                Moeda.Compacto(a.ValorParado),
                $"{Sem(paradas.Sum(l => l.Valor))} med. · {Sem(processosParados.Sum(p => p.Valor))} reaj."
                    + (semData != 0 ? $" · {Sem(semData)} s/ data" : string.Empty),
                a.ValorParado != 0 ? Tom.Alerta : Tom.Normal,
                new(
                    "Parados no órgão",
                    [
                        .. Lista(paradas, $"Medições sem andamento há mais de {Limite} dias", CoresDeContratos.Critico),
                        .. ListaDeProcessos(processosParados, "Reajustes parados"),
                    ],
                    semData != 0
                        ? $"{Moeda.Compacto(semData)} estão no órgão sem data de andamento informada pela SOP: não entram na "
                            + "contagem de dias."
                        : null)),
            new(
                "Reajustes",
                Moeda.Compacto(a.Processos.Sum(p => p.Valor)),
                $"{Sem(processosNaEmpresa.Sum(p => p.Valor))} sem protocolo · {Sem(processosParados.Sum(p => p.Valor))} +{Limite} d",
                detalhe: new("Reajustes", [.. ListaDeProcessos(a.Processos, "Reajustes por processo")])),
        ];
    }

    public ItemDeContratos Cartao(LinhaAReceber l, ICommand abrir) => new()
    {
        Chave = "m" + l.Dados.Id,
        Titulo = (l.Inconsistencia is null ? string.Empty : "⚠ ") + Rotulo(l.Dados),
        Subtitulo = $"{l.Curto} · {NomesDoAcompanhamento.Unidade(string.IsNullOrEmpty(l.Dados.Unidade) ? l.Dados.Status : l.Dados.Unidade)}",
        Valor = Sem(l.Valor),
        Cor = CorDoNivel(l.Nivel, l.SemData),
        Alerta = l.Inconsistencia is not null,
        Acao = abrir,
    };

    public ItemDeContratos CartaoDoProcesso(ProcessoDeReajuste p, ICommand abrir)
    {
        var linha = p.SemProtocolo
            ? $"competência {Texto.Mes(p.Linhas[0].Dados.Competencia)}"
            : $"{(p.Tramitou is null ? "sem data" : p.Dias + "d parada")} · "
                + (string.IsNullOrEmpty(p.Unidade) ? string.Empty : NomesDoAcompanhamento.Unidade(p.Unidade))
                + (p.Tramitou is { } t ? $" desde {TextosDeContratos.DiaEMes(t)}" : string.Empty);
        return new()
        {
            Chave = "p" + p.Chave,
            Titulo = $"{NomesDoAcompanhamento.Curto(p.Obra)} · {FaixaDeBms(p.Bms)}",
            Subtitulo = linha,
            Valor = Sem(p.Valor),
            Cor = p.SemProtocolo ? CoresDeContratos.SemPendencia : CorDoNivel(p.Nivel, p.SemData),
            Etiquetas = p.SemProtocolo
                ? [new("SEM PROTOCOLO", CoresDeContratos.EtiquetaAmbar, CoresDeContratos.TextoAmbar)]
                : [],
            Acao = abrir,
        };
    }

    /// <summary>O "+N" da web: quantos não estão à vista e quanto somam.</summary>
    public static string RotuloDoResto(IReadOnlyList<decimal> valores) =>
        $"Ver mais {valores.Count - SecaoDaEsteira.CartoesNaTela} ({Moeda.Compacto(valores.Skip(SecaoDaEsteira.CartoesNaTela).Sum())})";

    public IReadOnlyList<DiaDeAtualizacoes> Atualizacoes(int quantidade, Func<int, ICommand?> abrir) =>
        [.. analise.Dados.Eventos.Take(quantidade)
            .Select((e, i) => (Evento: e, Indice: i))
            .GroupBy(x => DateOnly.FromDateTime(x.Evento.Quando))
            .Select(g => new DiaDeAtualizacoes(Dia(g.Key), [.. g.Select(x => Atualizacao(x.Evento, x.Indice, abrir))]))];

    public IReadOnlyList<ItemDeContratos> Recebimentos(Func<int, ICommand?> abrir) =>
        [.. analise.Dados.Recebimentos.Select((r, i) => new ItemDeContratos
        {
            Chave = "r" + i,
            Titulo = $"{TextosDeContratos.DiaEMes(r.Data)} · {NaObra(r.Obra, r.Tipo, r.Bm)}",
            Subtitulo = Fonte(r.Fonte, r.Base),
            Valor = Moeda.Compacto(r.Valor),
            Acao = abrir(r.Medicao),
        })];

    public IReadOnlyList<ItemDeContratos> Contratos()
    {
        var contratos = analise.PorContrato().Take(AnaliseDoAcompanhamento.ContratosNoQuadro).ToList();
        var maior = contratos.Select(k => k.Total).Append(1).Max();
        return [.. contratos.Select(k =>
        {
            var atual = k.Contrato.ValorAtualizado ?? 0;
            return new ItemDeContratos
            {
                Chave = "k" + k.Contrato.Id,
                Titulo = Apelido(k.Contrato.Nome),
                Valor = Moeda.Compacto(k.Total),
                Barra =
                [
                    new(k.NaEmpresa, CoresDeContratos.NaEmpresa), new(k.NoOrgao, CoresDeContratos.Recebido),
                    new(Math.Max(0, maior - k.Total), string.Empty),
                ],
                Detalhe = new(k.Contrato.Nome,
                [
                    new("Na empresa", Texto.Reais(k.NaEmpresa), CoresDeContratos.NaEmpresa),
                    new("No órgão", Texto.Reais(k.NoOrgao), CoresDeContratos.Recebido),
                    new("Contrato + aditivos", atual != 0 ? Texto.Reais(atual) : "não informado"),
                    new("Medido até hoje (bruto)", Texto.Reais(k.Contrato.MedidoBruto)
                        + (atual != 0 ? $" · {Texto.Porcento(k.Contrato.MedidoBruto / atual)}" : string.Empty)),
                    new("Recebido (líquido)", Texto.Reais(k.Contrato.Recebido)),
                ]),
            };
        })];
    }

    public GraficoDeColunas Mensal(int selecionada)
    {
        var colunas = analise.Dados.Mensal.Select(m =>
        {
            var pendente = m.Medido - m.Recebido;
            return new Coluna(
                Meses[m.Mes.Month - 1],
                [
                    new(m.Recebido, CoresDeContratos.Recebido),
                    new(pendente > 1 ? pendente : 0, analise.Antigo(m) ? CoresDeContratos.Atencao : CoresDeContratos.AReceber),
                ],
                Nota: pendente > 1000 ? Texto.Eixo(pendente) : null);
        }).ToList();
        var descricao = $"Medido e recebido por mês. {TituloDoMensal}. " + string.Join("; ", analise.Dados.Mensal.Select(m =>
            $"{Texto.Mes(m.Mes)}: medido {Moeda.Compacto(m.Medido)}, recebido {Moeda.Compacto(m.Recebido)}"));
        return new(colunas, descricao, selecionada);
    }

    public Detalhe Mes(MesAcompanhado m) => new(
        $"{Texto.Mes(m.Mes)} (competência)",
        [
            new("Recebido", Texto.Reais(m.Recebido), CoresDeContratos.Recebido),
            new("A receber", Texto.Reais(m.Medido - m.Recebido), analise.Antigo(m) ? CoresDeContratos.Atencao : CoresDeContratos.AReceber),
            new("Medido (líquido)", Texto.Reais(m.Medido)),
        ]);

    // ---------- fichas ----------

    public static IReadOnlyList<MarcoDaLinha> LinhaDoTempo(LinhaAReceber l)
    {
        var r = l.Dados;
        var atual = l.Etapa switch
        {
            EtapaDaEsteira.EmPreparacao => 1,
            EtapaDaEsteira.FaltaProtocolar => 2,
            EtapaDaEsteira.AguardandoPagamento => 4,
            _ => 3,
        };
        (string Nome, string Nota)[] marcos =
        [
            ("Medida", $"competência {Texto.Mes(r.Competencia)}"),
            ("Assinada e validada na obra", string.Empty),
            (r.Orgao != ObraDoContrato.Prefeitura ? "Protocolada na SOP" : "Entregue à prefeitura",
                !string.IsNullOrEmpty(r.Protocolo) ? r.Protocolo : r.Entrega is { } e ? TextosDeContratos.DiaEMes(e) : string.Empty),
            ("Empenho", string.Empty),
            ("Pagamento", r.UltimoRecebimento is { } u ? $"parcial em {TextosDeContratos.DiaEMes(u)}" : string.Empty),
        ];
        var sub = l.NaEmpresa ? l.Texto : string.Empty;
        return [.. marcos.Select((m, i) => new MarcoDaLinha(
            m.Nome,
            i == atual ? string.Join(" · ", new[] { m.Nota, sub }.Where(t => t.Length > 0)) : m.Nota,
            i < atual,
            i == atual))];
    }

    /// <summary>Datas com nomes fixos (revisão do especialista): nunca conta dias a partir da competência para item no órgão.</summary>
    public IReadOnlyList<DataDaFicha> Datas(LinhaAReceber l)
    {
        var r = l.Dados;
        var andamento = r.Orgao == ObraDoContrato.Prefeitura ? "Entregue à prefeitura" : "Último andamento na SOP";
        DataDaFicha linha;
        if (l.NaEmpresa)
        {
            linha = new(andamento, "— (ainda sem protocolo)");
        }
        else if ((r.Tramitou ?? r.Entrega) is { } data)
        {
            var dias = analise.DiasDesde(data);
            linha = new(andamento, $"{Formato.Data(data)} · há {dias} dias", TomDosDias(dias));
        }
        else
        {
            linha = new(andamento, "sem data · a SOP não informa a data");
        }

        var situacao = string.Join(" · ", new[] { r.Situacao, r.Unidade }.Where(t => !string.IsNullOrEmpty(t)));
        var datas = new List<DataDaFicha>
        {
            new("Competência", "medição de " + Texto.Mes(r.Competencia)),
            linha,
            new("Situação atual na SOP",
                situacao.Length > 0 ? situacao : $"— ({(l.NaEmpresa ? "ainda não pedido" : "o robô não leu")})"),
        };
        if (r.Mudou is { } mudou)
        {
            datas.Add(Mudanca(mudou, mudou.Autor));
        }

        datas.Add(new("Última verificação do robô", Verificacao));
        return datas;
    }

    public static IReadOnlyList<MarcoDaLinha> LinhaDoTempo(ProcessoDeReajuste p)
    {
        var sem = p.SemProtocolo;
        var naSop = sem
            ? string.Empty
            : (string.IsNullOrEmpty(p.Unidade) ? "unidade não lida" : p.Unidade.Split(" - ")[0])
                + (p.Tramitou is { } t ? $" desde {TextosDeContratos.DiaEMes(t)}" : string.Empty);
        return
        [
            new("Pedido", sem ? "ainda não pedido" : "protocolo " + p.Protocolo, !sem, sem),
            new("Na SOP", naSop, false, !sem),
            new("Pago", "conferido à mão", false, false),
        ];
    }

    public IReadOnlyList<DataDaFicha> Datas(ProcessoDeReajuste p)
    {
        var competencias = p.Linhas.Select(l => Texto.Mes(l.Dados.Competencia)).Distinct().ToList();
        const string Tramitacao = "Última tramitação no Suite";
        var datas = new List<DataDaFicha>
        {
            new("Competência", competencias.Count > 1 ? $"{competencias[0]} a {competencias[^1]}" : "medição de " + competencias[0]),
            p.SemProtocolo ? new(Tramitacao, "— (ainda não pedido)")
                : p.Tramitou is { } t ? new(Tramitacao, $"{Formato.Data(t)} · há {p.Dias} dias",
                    p.Nivel == 2 ? Tom.Alerta : p.Nivel == 1 ? Tom.Aviso : Tom.Normal)
                : new(Tramitacao, "sem data · o robô não leu a data"),
            new("Unidade atual", p.SemProtocolo ? "— (ainda não pedido)" : string.IsNullOrEmpty(p.Unidade) ? "—" : p.Unidade),
            new("Situação", p.SemProtocolo || string.IsNullOrEmpty(p.Situacao) ? "—" : p.Situacao),
        };
        if (p.Mudou is { } mudou)
        {
            datas.Add(Mudanca(mudou, Autor(mudou.Autor, TipoDeMedicao.Reajuste)));
        }

        datas.Add(new("Última leitura do robô", Verificacao));
        return datas;
    }

    public static string TituloDaMedicao(MedicaoAReceber r) => $"{r.Obra} · {TextosDeContratos.Bm(r.Bm)}";

    public static string SubtituloDaMedicao(MedicaoAReceber r) =>
        $"{r.Contrato} · bruto {Texto.Reais(r.Bruto)} · a receber {Texto.Reais(r.AReceber)} (líquido) · {NomesDoAcompanhamento.Status(r.Status)}";

    public static string AvisoDaMedicao(string? inconsistencia) =>
        inconsistencia is null ? string.Empty : $"⚠ {char.ToUpperInvariant(inconsistencia[0])}{inconsistencia[1..]}.";

    public static string SubtituloDoProcesso(ProcessoDeReajuste p) =>
        $"{p.Contrato} · {(p.Protocolo is null ? "sem protocolo" : "NUP " + p.Protocolo)} · a receber {Texto.Reais(p.Valor)} (líquido) · "
        + TextosDeContratos.Plural(p.Linhas.Count, "BM", "BMs");

    public static IReadOnlyList<ItemDeContratos> BmsDoProcesso(ProcessoDeReajuste p)
    {
        var maior = p.Linhas.Select(l => l.Valor).Append(1).Max();
        return [.. p.Linhas.Select(l => new ItemDeContratos
        {
            Chave = "b" + l.Dados.Id,
            Titulo = TextosDeContratos.Bm(l.Dados.Bm),
            Subtitulo = Texto.Mes(l.Dados.Competencia),
            Valor = Texto.Reais(l.Valor),
            Barra = p.Linhas.Count > 1
                ? [new(l.Valor, CoresDeContratos.AReceber), new(maior - l.Valor, string.Empty)]
                : [],
        })];
    }

    public static IReadOnlyList<ItemDeContratos> Notas(MedicaoAReceber r, IReadOnlyList<NotaFiscalDaMedicao> notas)
    {
        var itens = notas.Select((n, i) => new ItemDeContratos
        {
            Chave = "n" + i,
            Titulo = $"{TextosDeContratos.DiaEMes(n.Data)} · NF {n.Numero}"
                + (string.IsNullOrEmpty(n.Empenho) ? string.Empty : $" · empenho {n.Empenho}"),
            Subtitulo = (n.Aberto > 0.005m ? $"falta receber {Texto.Reais(n.Aberto)}" : "recebida") + " · ligada " + Regra(n.Regra),
            Complemento = Cortar(n.Texto, 160),
            Valor = Texto.Reais(n.Valor),
        }).ToList();
        var semNota = r.Bruto - notas.Sum(n => n.Valor);
        if (itens.Count > 0 && semNota > 1)
        {
            itens.Add(new() { Chave = "sem", Titulo = "Ainda sem nota (bruto)", Valor = Texto.Reais(semNota) });
        }

        return itens;
    }

    public static IReadOnlyList<ItemDeContratos> RecebimentosNoErp(IReadOnlyList<RecebimentoNoErp> lista) =>
        [.. lista.Select((x, i) => new ItemDeContratos
        {
            Chave = "x" + i,
            Titulo = $"{TextosDeContratos.DiaEMes(x.Data)} · {Fonte(x.Fonte, x.Base)}",
            Subtitulo = Cortar(x.Historico, 90),
            Valor = Texto.Reais(x.Valor),
        })];

    public static ItemDeContratos Pago(ProcessoPago p, ICommand abrir) => new()
    {
        Chave = "g" + p.Itens[0].Id,
        Titulo = $"{NomesDoAcompanhamento.Curto(p.Obra)} · {FaixaDeBms([.. p.Itens.Select(i => i.Bm ?? 0).Order()])}",
        Subtitulo = p.Protocolo ?? "sem protocolo",
        Valor = Texto.Reais(p.Valor),
        Acao = abrir,
    };

    public static string SubtituloDoPago(ProcessoPago p) =>
        $"{p.Contrato} · {(p.Protocolo is null ? "sem protocolo" : "NUP " + p.Protocolo)} · {Texto.Reais(p.Valor)} (líquido) · "
        + TextosDeContratos.Plural(p.Itens.Count, "BM", "BMs");

    public static IReadOnlyList<ItemDeContratos> BmsPagos(ProcessoPago p) =>
        [.. p.Itens.Select(i => new ItemDeContratos
        {
            Chave = "i" + i.Id,
            Titulo = $"{TextosDeContratos.Bm(i.Bm)} · {Texto.Mes(i.Competencia)}",
            Subtitulo = i.PagoEm is { } d ? $"pago em {TextosDeContratos.DiaEMes(d)}" : "pago antes da migração",
            Valor = Texto.Reais(i.Liquido),
        })];

    public static string NomeDoProcesso(ProcessoDeReajuste p) => Apelido(p.Obra) + (p.Linhas.Count > 1
        ? $" · {p.Linhas.Count} BMs ({p.Bms[0]}–{p.Bms[^1]})"
        : $" · reaj. {TextosDeContratos.Bm(p.Linhas[0].Dados.Bm)}");

    public static string Rotulo(MedicaoAReceber r) => NaObra(r.Obra, r.Tipo, r.Bm);

    private ItemDeContratos Atualizacao(EventoDeMedicao e, int indice, Func<int, ICommand?> abrir)
    {
        var mudancas = e.Mudancas.OrderBy(m => Array.IndexOf(Ordem, m.Tipo)).ToList();
        var linhas = mudancas.Take(3).Select(m => m.Texto).ToList();
        if (mudancas.Count > 3)
        {
            linhas.Add($"+{mudancas.Count - 3} {(mudancas.Count - 3 == 1 ? "mudança" : "mudanças")}");
        }

        var andamento = mudancas.Count > 0 && mudancas[0].Tipo is "status" or "processo" or "protocolo" or "nova";
        var autor = Autor(e.Autor, e.Tipo);
        return new()
        {
            Chave = "e" + indice,
            Titulo = NaObra(e.Obra, e.Tipo, e.Bm),
            Subtitulo = string.Join('\n', linhas),
            Complemento = $"{Hora(e.Quando)} · {autor}",
            Cor = andamento ? CoresDeContratos.Recebido : CoresDeContratos.SemPendencia,
            Detalhe = new(
                $"{e.Obra} · {TextosDeContratos.Bm(e.Bm)}",
                [.. mudancas.Select(m => new LinhaDeDetalhe(m.Texto, string.Empty))],
                $"{autor} · {TextosDeContratos.DiaEMes(DateOnly.FromDateTime(e.Quando))} {Hora(e.Quando)}"),
            RotuloDaAcao = "Abrir medição",
            Acao = abrir(e.Medicao),
        };
    }

    private string Dia(DateOnly dia)
    {
        var data = TextosDeContratos.DiaEMes(dia);
        return dia == Hoje ? $"Hoje · {data}"
            : dia == Hoje.AddDays(-1) ? $"Ontem · {data}"
            : $"{Semana[(int)dia.DayOfWeek]} · {data}";
    }

    private DataDaFicha Mudanca(UltimaMudanca m, string autor) => m.Carga
        ? new("Última mudança percebida", $"carga inicial do sistema em {TextosDeContratos.DiaEMes(DateOnly.FromDateTime(m.Quando))}")
        : new("Última mudança percebida", $"{Quando(m.Quando)} · {autor}", Nota: m.Texto);

    private string Quando(DateTime q)
    {
        var dia = DateOnly.FromDateTime(q);
        return $"{(dia == Hoje ? "hoje" : Formato.Data(dia))} {Hora(q)}";
    }

    private static Tom TomDosDias(int dias) =>
        dias > Limite ? Tom.Alerta : dias > AnaliseDoAcompanhamento.LimiteDeAtencao ? Tom.Aviso : Tom.Normal;

    private static IEnumerable<LinhaDeDetalhe> Lista(IReadOnlyList<LinhaAReceber> linhas, string titulo, string cor)
    {
        var ordenadas = linhas.OrderByDescending(l => l.Valor).ToList();
        yield return new($"{titulo} · {Texto.Reais(ordenadas.Sum(l => l.Valor))}", string.Empty, cor);
        foreach (var l in ordenadas.Take(9))
        {
            yield return new(Rotulo(l.Dados), Texto.Reais(l.Valor));
        }

        if (ordenadas.Count > 9)
        {
            yield return new($"+ {ordenadas.Count - 9} outras", Texto.Reais(ordenadas.Skip(9).Sum(l => l.Valor)));
        }
    }

    private static IEnumerable<LinhaDeDetalhe> ListaDeProcessos(IReadOnlyList<ProcessoDeReajuste> processos, string titulo)
    {
        yield return new(titulo, string.Empty);
        foreach (var p in processos)
        {
            yield return new(
                NomeDoProcesso(p) + (p.SemProtocolo ? " · sem protocolo" : string.Empty),
                Texto.Reais(p.Valor),
                CorDoNivel(p.Nivel, p.SemData));
        }
    }

    private static string FaixaDeBms(IReadOnlyList<int> bms) => bms.Count > 1
        ? $"{bms.Count} BMs ({bms[0]}–{bms[^1]})"
        : "reaj. BM " + (bms[0] != 0 ? bms[0].ToString(CultureInfo.InvariantCulture) : "—");

    private static string CorDoNivel(int nivel, bool semData) => semData ? CoresDeContratos.SemData
        : nivel == 2 ? CoresDeContratos.Critico
        : nivel == 1 ? CoresDeContratos.Atencao
        : CoresDeContratos.SemPendencia;

    private static string NaObra(string obra, TipoDeMedicao tipo, int? bm) =>
        $"{Apelido(obra)} · {(tipo == TipoDeMedicao.Reajuste ? "reaj. " : string.Empty)}{TextosDeContratos.Bm(bm)}";

    private static string Apelido(string obra) => NomesDoAcompanhamento.Apelido(obra);

    // O robô grava com o usuário "Robô SOP"; para reajuste a fonte é o Suite CE.
    private static string Autor(string autor, TipoDeMedicao tipo) =>
        autor == Robo && tipo == TipoDeMedicao.Reajuste ? "Robô (Suite)" : autor;

    private static string Fonte(string fonte, string baseDoValor) =>
        fonte + (baseDoValor == RecebimentoDaMedicao.BaseBruta ? " · valor da nota" : string.Empty);

    private static string Regra(string regra) => regra switch
    {
        "DIGITADA" => "nº digitado na medição",
        "TEXTO" => "pelo texto da nota",
        "VALOR" => "pelo valor",
        _ => regra,
    };

    private static string Cortar(string? texto, int tamanho) =>
        string.IsNullOrEmpty(texto) ? string.Empty : texto.Length <= tamanho ? texto : texto[..tamanho];

    private static string Hora(DateTime q) => q.ToString("HH':'mm", CultureInfo.InvariantCulture);

    private static string Sem(decimal valor) => TextosDeContratos.SemSimbolo(valor);

    private static string Processos(int n) => TextosDeContratos.Plural(n, "processo", "processos");
}
