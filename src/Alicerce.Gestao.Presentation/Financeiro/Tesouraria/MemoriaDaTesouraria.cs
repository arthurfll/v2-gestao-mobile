using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>
/// "Como chegou neste número": a memória de cálculo de cada aba. Porte de <c>memoria</c> e <c>quadroReceber</c>
/// (frontend/src/paginas/tesouraria/desenho.ts; mockup v2 aprovado em 25/09/2026).
/// </summary>
public sealed class MemoriaDaTesouraria(
    ProjecaoDeCaixa caixa, SimulacaoDeCaixa simulacao, ProjecaoDasSemanas noErp, ProjecaoDasSemanas cenario)
{
    private const int Semanas = ProjecaoDeCaixa.Semanas;
    private const int MaioresTitulos = 60;
    private const int MaioresVencidos = 80;
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private DadosDaTesouraria Dados => caixa.Dados;

    private Premissas Premissas => simulacao.Premissas;

    /// <param name="semana">Semana pedida na aba "Semana"; negativo é a pior da janela.</param>
    public IReadOnlyList<BlocoDaMemoria> Montar(AbaDaMemoria aba, int semana = -1) => aba switch
    {
        AbaDaMemoria.Semana => Semana(semana < 0 ? cenario.SemanaDoMenor : semana),
        AbaDaMemoria.Hoje => Hoje(),
        AbaDaMemoria.AReceber => AReceber(),
        AbaDaMemoria.ContasLancadas => ContasLancadas(),
        AbaDaMemoria.Atrasados => Atrasados(),
        AbaDaMemoria.NaoLancado => NaoLancado(),
        AbaDaMemoria.NovasMedicoes => NovasMedicoes(),
        AbaDaMemoria.Fim => Fim(),
        _ => Cenarios(),
    };

    private static string Brl(decimal v) => Texto.Reais(v);

    private static string Comp(decimal v, int casas = 2) => Moeda.Compacto(v, casas);

    private static string Dm(DateOnly d) => TextosDaTesouraria.DiaEMes(d);

    private static string Dia(DateOnly d) => Formato.Data(d);

    private static string Inteiro(int v) => v.ToString(CultureInfo.InvariantCulture);

    private static LinhaDaConta L(string rotulo, string valor, bool total = false) => new(rotulo, valor, total);

    private static ContaDeBloco Conta(params LinhaDaConta?[] linhas) => new([.. linhas.OfType<LinhaDaConta>()]);

    private static NotaDeBloco Regra(string texto) => new(texto, TipoDeNota.Regra);

    private static NotaDeBloco Aviso(string texto) => new(texto, TipoDeNota.Aviso);

    private static TabelaDeBloco Tabela(
        string[] cabecalho, IEnumerable<string[]> linhas, int nome, int valor, string[]? total = null, int destaque = -1) =>
        new(cabecalho, [.. linhas], nome, valor, total, destaque);

    private static IEnumerable<int> TodasAsSemanas() => Enumerable.Range(0, Semanas);

    private string RotuloDaSemana(int w) => $"{w + 1} · {Dm(caixa.Janela[w].De)}–{Dm(caixa.Janela[w].Ate)}";

    private List<BlocoDaMemoria> Semana(int w)
    {
        var t = cenario;
        var livre = caixa.LimiteLivre;
        return
        [
            new TituloDeBloco($"Semana {w + 1} ({Dia(caixa.Janela[w].De)} a {Dia(caixa.Janela[w].Ate)})"
                + (w == t.SemanaDoMenor ? " — a pior da janela" : string.Empty)),
            Conta(
                L("Caixa no início da semana", Brl(w > 0 ? t.Saldo[w - 1] : caixa.CaixaDeHoje)),
                L("+ A receber (medições já feitas)", Brl(t.Entradas[w])),
                L("+ Novas medições (estimativa)", Brl(t.MedicaoEstimada[w])),
                L("− Contas lançadas no ERP", Brl(-(t.Saidas[w] - t.Atrasados[w]))),
                L("− Não lançado (estimativa)", Brl(-t.GastoEstimado[w])),
                t.Atrasados[w] != 0 ? L("− Atrasados regularizados", Brl(-t.Atrasados[w])) : null,
                L("= Caixa no fim da semana", Brl(t.Saldo[w]), true)),
            t.Menor < 0
                ? new NotaDeBloco(
                    $"No pior momento faltam {Comp(-t.Menor, 1)}. O limite bancário livre é {Comp(livre)} ({Comp(caixa.LimiteUsado)} de {Comp(caixa.LimiteTotal)} já usados) — a diferença precisa de crédito ponte, antecipação de recebíveis ou adiar pagamentos.",
                    t.Menor < -livre ? TipoDeNota.Aviso : TipoDeNota.Regra)
                : Regra("O caixa não fica negativo neste cenário."),
            Tabela(
                ["Semana", "Entra", "Sai", "Caixa no fim"],
                TodasAsSemanas().Select(k => new[]
                {
                    RotuloDaSemana(k), Brl(t.Entradas[k] + t.MedicaoEstimada[k]), Brl(t.Saidas[k] + t.GastoEstimado[k]),
                    Brl(t.Saldo[k]),
                }),
                0, 3, destaque: w),
        ];
    }

    private List<BlocoDaMemoria> Hoje()
    {
        var saldoDe = Dados.Contas[0].Data;
        var atraso = ProjecaoDeCaixa.DiasEntre(saldoDe, Dados.Hoje);
        var texto = $"Saldo do último lançamento em Saldo Bancário: {Dia(saldoDe)}"
            + (atraso > 1
                ? $" — {atraso} dias atrás. O que entrou e saiu depois ainda não aparece; lance o saldo do dia para a projeção ficar certa."
                : ".");
        return
        [
            Conta(
                L("Saldo em conta", Brl(caixa.EmConta)),
                L("+ Aplicado livre (resgate no dia)", Brl(caixa.AplicadoLivre)),
                L("= Caixa de hoje", Brl(caixa.CaixaDeHoje), true),
                L("Limite bancário total", Brl(caixa.LimiteTotal)),
                L("− já usado", Brl(-caixa.LimiteUsado)),
                L("= Limite livre", Brl(caixa.LimiteLivre), true),
                L("Posição líquida (caixa − limite usado)", Brl(caixa.PosicaoLiquida), true)),
            atraso > 1 ? Aviso(texto) : Regra(texto),
            Tabela(
                ["Empresa", "Banco", "Conta", "Em conta", "Aplicado livre", "Limite usado"],
                Dados.Contas.OrderByDescending(c => c.SaldoEmConta + c.AplicadoLivre).Select(c => new[]
                {
                    c.Empresa, c.Banco, c.Descricao, Brl(c.SaldoEmConta), Brl(c.AplicadoLivre), Brl(c.LimiteUtilizado),
                }),
                1, 3),
        ];
    }

    private List<BlocoDaMemoria> AReceber()
    {
        var medicoes = Dados.Receber.Where(r => r.Tipo == ItemAReceber.Medicao).ToList();
        var reajustes = Dados.Receber.Where(r => r.Tipo == ItemAReceber.Reajuste).ToList();
        var juros = caixa.Protocoladas * simulacao.AnteciparPorcento / 100 * simulacao.JurosAoMes / 200;
        var blocos = new List<BlocoDaMemoria>
        {
            Conta(
                L($"Medições protocoladas ({medicoes.Count(r => r.Protocolada)})", Brl(caixa.Protocoladas)),
                L($"Medições ainda não protocoladas ({medicoes.Count(r => !r.Protocolada)})", Brl(caixa.NaoProtocoladas)),
                simulacao.Reajustes ? L("Reajustes (simulação ligada)", Brl(caixa.Reajustes)) : null,
                simulacao.AnteciparPorcento != 0 ? L("Antecipação: juros do banco", Brl(-juros)) : null,
                L("= A receber nas 13 semanas", Brl(noErp.Entradas.Sum()), true)),
            Regra($"Protocolada entra nas semanas 1 a 5 (até {Dm(caixa.Janela[4].Ate)}); não protocolada, nas semanas 6 a 9 ({Dm(caixa.Janela[5].De)} a {Dm(caixa.Janela[8].Ate)}), dividida igualmente"
                + (simulacao.AtrasoDias != 0 ? $", com {simulacao.AtrasoDias} dias de atraso da SOP (simulação)" : string.Empty)
                + $". Confere com o histórico: {Texto.Porcento(caixa.Recebido(60))} do valor chega em até 60 dias do fim da competência. Valor bruto é o da medição; valor líquido é o que ainda falta receber, já sem a retenção."),
        };
        if (!simulacao.Reajustes)
        {
            blocos.Add(Aviso($"Fora da conta: {reajustes.Count} reajustes ({Comp(caixa.Reajustes)}), sem data. Dá para incluir em Simular › Mais."));
        }

        // Um quadro para as medições e outro para os reajustes, cada um com o seu total (01/12/2026).
        blocos.AddRange(QuadroDoReceber("Medições", [.. Dados.Receber.Where(r => r.Tipo != ItemAReceber.Reajuste)]));
        blocos.AddRange(QuadroDoReceber("Reajustes", reajustes));
        return blocos;
    }

    // "A receber": Contrato · Obra · BM · Valor bruto · Valor líquido · Competência · Situação (30/11/2026).
    private static IEnumerable<BlocoDaMemoria> QuadroDoReceber(string titulo, IReadOnlyList<ItemAReceber> itens)
    {
        if (itens.Count == 0)
        {
            return [];
        }

        return
        [
            new TituloDeBloco(titulo),
            Tabela(
                ["Contrato", "Obra", "BM", "Valor bruto", "Valor líquido", "Competência", "Situação"],
                TextoDoReceber.Ordenar(itens).Select(r => new[]
                {
                    TextoDoReceber.NumeroDoContrato(r.Numero), TextoDoReceber.NomeDaObra(r.Obra),
                    r.Bm is { } bm ? Inteiro(bm) : string.Empty, Brl(r.Bruto), Brl(r.Valor), Texto.Mes(r.Competencia),
                    TextoDoReceber.Situacao(r),
                }),
                1, 4,
                [
                    "Total", $"{itens.Count} itens", string.Empty, Brl(itens.Sum(r => r.Bruto)), Brl(itens.Sum(r => r.Valor)),
                    string.Empty, string.Empty,
                ]),
        ];
    }

    private List<BlocoDaMemoria> ContasLancadas()
    {
        var divida = caixa.Futuros.Where(t => t.Divida).Sum(t => t.Valor);
        var demais = caixa.Futuros.Where(t => !t.Divida).Sum(t => t.Valor);
        return
        [
            Conta(
                L($"Títulos no ERP com vencimento de {Dm(Dados.Hoje)} a {Dm(caixa.Fim)} ({caixa.Futuros.Count})", Brl(caixa.Lancado.Sum())),
                L("· parcelas de empréstimos e financiamentos", Brl(divida)),
                L("· demais contas (folha, fornecedores, impostos…)", Brl(demais)),
                simulacao.AdiarSemanas != 0
                    ? L($"Simulação: adiar {simulacao.AdiarSemanas} semana(s) o que pode esperar", "ver por semana")
                    : null),
            Regra("Cada título entra na semana do vencimento. As parcelas de empréstimos e financiamentos já estão no ERP até o fim dos contratos e entram só por aqui. As demais contas costumam ser lançadas perto do vencimento — o que falta está em \"Não lançado\"."),
            Tabela(
                ["Semana", "Lançado", "Empréstimos e financ.", "Demais contas"],
                TodasAsSemanas().Select(w => new[]
                {
                    RotuloDaSemana(w), Brl(caixa.Lancado[w]), Brl(caixa.Lancado[w] - caixa.LancadoSemDivida[w]),
                    Brl(caixa.LancadoSemDivida[w]),
                }),
                0, 1, ["Total", Brl(caixa.Lancado.Sum()), Brl(divida), Brl(demais)]),
            new TituloDeBloco("Maiores títulos"),
            Tabela(
                ["Vencimento", "Credor", "Obra", "Grupo", "Valor", "ERP"],
                caixa.Futuros.OrderByDescending(t => t.Valor).Take(MaioresTitulos)
                    .Select(t => new[] { Dia(t.Data), t.Credor, t.Obra, t.Grupo, Brl(t.Valor), t.Erp }),
                1, 4),
        ];
    }

    private List<BlocoDaMemoria> Atrasados()
    {
        (string Rotulo, int De, int Ate)[] faixas =
            [("até 30 dias", 0, 30), ("31 a 90 dias", 31, 90), ("mais de 90 dias", 91, int.MaxValue)];
        var escolhidos = caixa.Atrasados(Premissas.Atrasados);
        var quais = Premissas.Atrasados == PagamentoDeAtrasados.MaisDeTrintaDias ? "os com mais de 30 dias" : "todos";
        var blocos = new List<BlocoDaMemoria>
        {
            new ContaDeBloco(
            [
                .. faixas.Select(f => L($"vencido há {f.Rotulo}", Brl(caixa.Vencidos
                    .Where(t => caixa.Idade(t) >= f.De && caixa.Idade(t) <= f.Ate).Sum(t => t.Valor)))),
                L("= Vencidos sem baixa", Brl(caixa.Vencidos.Sum(t => t.Valor)), true),
                L(Premissas.Atrasados == PagamentoDeAtrasados.Nenhum
                    ? "Neste cenário: continuam rolando (nada a mais é pago)"
                    : $"Neste cenário: pagar {quais} em {Premissas.Semanas} semana(s)",
                    Brl(-noErp.TotalDeAtrasados), true),
            ]),
            Regra("Os vencidos são reais e recentes: quase todos são de fornecedores que continuam recebendo pagamentos (atraso rolado, não conta paga sem baixa). O gasto médio (\"Não lançado\") já é o que se paga com o atraso de hoje; aqui entra só o que se decide pagar A MAIS para reduzir o atraso. Pagar todos de uma vez é o cenário pessimista."),
            Tabela(
                ["Vencimento", "Dias", "Credor", "Obra", "Grupo", "Valor", "ERP"],
                (escolhidos.Count > 0 ? escolhidos : caixa.Vencidos).Take(MaioresVencidos)
                    .Select(t => new[] { Dia(t.Data), Inteiro(caixa.Idade(t)), t.Credor, t.Obra, t.Grupo, Brl(t.Valor), t.Erp }),
                2, 5),
        };
        if (caixa.Vencidos.Count > MaioresVencidos)
        {
            blocos.Add(new NotaDeBloco(
                $"Mostrando os 80 maiores de {caixa.Vencidos.Count}; a lista completa está em Contas a pagar.", TipoDeNota.Dica));
        }

        return blocos;
    }

    private List<BlocoDaMemoria> NaoLancado()
    {
        var t = cenario;
        var gasto = caixa.Gasto(Premissas.Base);
        var meses = string.Join(", ", gasto.Meses.Select(m => Texto.Mes(m.Mes)));
        var comFim = simulacao.Fins.Count > 0;
        var blocos = new List<BlocoDaMemoria>
        {
            new TituloDeBloco($"1) Gasto por semana, sem empréstimos e financiamentos (média de {meses})"),
            Conta(
                L("Tudo que saiu do caixa", Brl(gasto.Saidas)),
                L("− parcelas de empréstimos e financiamentos (entram pelo lançado)", Brl(-gasto.Divida)),
                L("= Base", Brl(gasto.Saidas - gasto.Divida)),
                L($"÷ {gasto.Dias} dias × 7", string.Empty),
                L("= Gasto médio por semana", Brl(gasto.PorSemana), true)),
            Tabela(
                ["Mês", "Saiu", "Empréstimos e financ.", "Base"],
                gasto.Meses.Select(m => new[] { Texto.Mes(m.Mes), Brl(m.Saidas), Brl(m.Divida), Brl(m.Saidas - m.Divida) }),
                0, 3),
            new TituloDeBloco("2) Em cada semana: gasto médio − o que já está lançado (sem empréstimos)"),
        };
        if (comFim)
        {
            blocos.AddRange(ObrasTerminando());
        }

        string[] cabecalho = comFim
            ? ["Semana", "Gasto médio", "− Obras terminando", "Já lançado", "Falta lançar (estimado)"]
            : ["Semana", "Gasto médio", "Já lançado", "Falta lançar (estimado)"];
        string[] total = comFim
            ?
            [
                "Total", Brl(gasto.PorSemana * Semanas), Brl(-t.GastoQueSai.Sum()), Brl(caixa.LancadoSemDivida.Sum()),
                Brl(t.GastoEstimado.Sum()),
            ]
            : ["Total", Brl(gasto.PorSemana * Semanas), Brl(caixa.LancadoSemDivida.Sum()), Brl(t.GastoEstimado.Sum())];
        blocos.Add(Tabela(
            cabecalho,
            TodasAsSemanas().Select(w => comFim
                ? new[]
                {
                    RotuloDaSemana(w), Brl(gasto.PorSemana), Brl(-t.GastoQueSai[w]), Brl(caixa.LancadoSemDivida[w]),
                    Brl(t.GastoEstimado[w]),
                }
                : [RotuloDaSemana(w), Brl(gasto.PorSemana), Brl(caixa.LancadoSemDivida[w]), Brl(t.GastoEstimado[w])]),
            0, cabecalho.Length - 1, total));
        blocos.Add(Regra("O gasto cresceu em jun–ago por produção (combustível, CAP, folha de obra, locações) e acompanha a medição. O cenário Base usa 6 meses; o Pessimista, só os 3 últimos."));
        return blocos;
    }

    private IEnumerable<BlocoDaMemoria> ObrasTerminando()
    {
        var t = cenario;
        var desmobilizacao = t.Desmobilizacao.Sum();
        var efeito = t.GastoQueSai.Sum() - t.MedicaoQueSai.Sum() - desmobilizacao;
        var depois = string.Join("; ", simulacao.Fins.Select(f =>
        {
            var regime = caixa.Regime(f, Premissas.Base);
            var mede = f.TiraMedicao ? caixa.MedicaoDaObra(f.Obra, Premissas.Base) : 0;
            return $"{f.Obra} {(regime > 0 ? "deixa de gerar" : "deixa de consumir")} cerca de {Comp(Math.Abs(regime))}/mês (mede {Comp(mede)}, gasta {Comp(caixa.GastoMensalDaObra(f.Obra, Premissas.Base))})";
        }));
        return
        [
            new TituloDeBloco("3) Obras terminando (simulação): sai da média o gasto da obra depois do término"),
            Tabela(
                ["Obra", "Termina", "Contas vencem até", "Gasto médio/semana", "Gasto que deixa de sair na janela"],
                simulacao.Fins.Select(f =>
                {
                    var porSemana = caixa.GastoDaObra(f.Obra, Premissas.Base);
                    var corte = ProjecaoDeCaixa.CorteDoGasto(f);
                    var fora = caixa.Janela.Sum(s => porSemana
                        * (s.De > corte ? 1 : s.Ate <= corte ? 0 : ProjecaoDeCaixa.DiasEntre(corte, s.Ate) / 7m));
                    return new[] { f.Obra, Dia(f.Data), Dia(corte), Brl(porSemana), Brl(fora) };
                }),
                0, 4, ["Total", string.Empty, string.Empty, string.Empty, Brl(t.GastoQueSai.Sum())]),
            Regra($"As contas da obra continuam vencendo por alguns dias depois do término (fornecedores a prazo, folha, rescisões): prazo médio de pagamento no Sinalize em 2026 = 25 dias. Contas da obra já lançadas que vencem depois disso saem do \"já lançado\" ({Comp(t.LancadoQueSai.Sum())}), para não abater duas vezes."
                + (desmobilizacao != 0 ? $" Desmobilização informada: {Comp(desmobilizacao)} na semana do término." : string.Empty)
                + " A medição da obra sai a partir do término; a já feita continua a receber."),
            Aviso($"Efeito na janela: {Comp(efeito)} no caixa (gasto {Comp(-t.GastoQueSai.Sum())}, medição {Comp(-t.MedicaoQueSai.Sum())}"
                + (desmobilizacao != 0 ? $", desmobilização {Comp(-desmobilizacao)}" : string.Empty)
                + $"). É efeito de PRAZO: o custo para cerca de 30 dias após o término e a receita uns 52 dias depois. Depois da semana 13, {depois}"
                + (simulacao.Fins.Any(f => caixa.Regime(f, Premissas.Base) > 0) ? ": o buraco aparece no trimestre seguinte" : string.Empty)
                + "."),
        ];
    }

    private List<BlocoDaMemoria> NovasMedicoes()
    {
        var t = cenario;
        var ultimos = Dados.Medido.TakeLast(6).ToList();
        var mediaRecente = (ultimos.Sum(m => m.Valor) / (ultimos.Count == 0 ? 1 : ultimos.Count) / 1_000_000)
            .ToString("#,##0.##", Cultura);
        var porMes = TextosDaTesouraria.Milhoes(Premissas.Medicao);
        var linhas = caixa.Competencias.Select(c =>
        {
            var fracao = caixa.Recebido(ProjecaoDeCaixa.DiasEntre(ProjecaoDeCaixa.FimDoMes(c), caixa.Fim) + 1);
            return L($"Competência {Texto.Mes(c)}: R$ {porMes} mi × {Texto.Porcento(fracao)} recebido até {Dm(caixa.Fim)}",
                Brl(Premissas.Medicao * 1_000_000 * fracao));
        }).ToList();
        if (t.MedicaoQueSai.Sum() != 0)
        {
            linhas.Add(L("− Obras terminando (medição que deixa de existir)", Brl(-t.MedicaoQueSai.Sum())));
        }

        linhas.Add(L("= Novas medições na janela", Brl(t.MedicaoEstimada.Sum()), true));
        var blocos = new List<BlocoDaMemoria> { new ContaDeBloco(linhas) };
        var semReceita = simulacao.Fins.Where(f => f.TiraMedicao).ToList();
        if (semReceita.Count > 0)
        {
            blocos.Add(Regra("Obras terminando (simulação): sai da medição de cada mês, a partir do término, o que a obra mediu em média ("
                + string.Join("; ", semReceita.Select(f => $"{f.Obra}: {Comp(caixa.MedicaoDaObra(f.Obra, Premissas.Base))}/mês")) + ")."));
            blocos.Add(Aviso($"Atenção: a medição de R$ {porMes} mi/mês do cenário foi definida olhando a carteira toda (média recente R$ {mediaRecente} mi). Se ela já considerava o fim desta obra, tirar a medição de novo conta a queda duas vezes: nesse caso suba a medição/mês ou desmarque \"tirar também a medição\"."));
        }

        var dias = Math.Floor(caixa.DiasMediosDeRecebimento + 0.5m).ToString("0", CultureInfo.InvariantCulture);
        blocos.Add(Regra($"São as medições que ainda vão ser feitas (competências {string.Join(", ", caixa.Competencias.Select(Texto.Mes))}). Cada uma recebe pela curva real: das {caixa.PontosDaCurva} medições recebidas nos últimos 15 meses, {Texto.Porcento(caixa.Recebido(30))} do valor chegou em até 30 dias do fim da competência, {Texto.Porcento(caixa.Recebido(60))} em 60, {Texto.Porcento(caixa.Recebido(84))} em 84 e {Texto.Porcento(caixa.Recebido(120))} em 120 (média de {dias} dias)."));
        blocos.Add(Aviso($"Medição por mês do cenário: R$ {porMes} mi. Média dos últimos 6 meses: R$ {mediaRecente} mi. As obras que mais mediram estão terminando; daqui para frente o ritmo depende das obras com mais saldo de contrato."));
        blocos.Add(Tabela(
            ["Competência", "Medições", "Medido líquido (Alicerce)"],
            ultimos.Select(m => new[] { Texto.Mes(m.Mes), Inteiro(m.Medicoes), Brl(m.Valor) }), 0, 2));
        blocos.Add(new TituloDeBloco("Curva de recebimento"));
        int[] marcos = [15, 30, 45, 60, 75, 90, 120];
        blocos.Add(Tabela(
            ["Dias depois do fim da competência", "Recebido (acumulado)"],
            marcos.Select(d => new[] { Inteiro(d), Texto.Porcento(caixa.Recebido(d)) }), 0, 1));
        return blocos;
    }

    private List<BlocoDaMemoria> Fim()
    {
        var t = cenario;
        var recebido = noErp.Entradas.Sum();
        var lancado = noErp.Saidas.Sum() - noErp.TotalDeAtrasados;
        return
        [
            Conta(
                L("Caixa de hoje", Brl(caixa.CaixaDeHoje)),
                L("+ A receber", Brl(recebido)),
                L("− Contas lançadas", Brl(-lancado)),
                L("= Só o ERP (sem atrasados)", Brl(caixa.CaixaDeHoje + recebido - lancado), true),
                L("− Atrasados regularizados", Brl(-noErp.TotalDeAtrasados)),
                L("− Não lançado (estimativa)", Brl(-t.GastoEstimado.Sum())),
                L("+ Novas medições (estimativa)", Brl(t.MedicaoEstimada.Sum())),
                L($"= Caixa em {Dia(caixa.Fim)}", Brl(t.Saldo[Semanas - 1]), true)),
            Regra($"A semana 13 vai de {Dia(caixa.Janela[12].De)} a {Dia(caixa.Fim)}. A janela é móvel: a semana 1 começa sempre hoje. 13 semanas = um trimestre, o horizonte padrão de fluxo de caixa de tesouraria. Para decidir, o número que importa é a pior semana, não o fim."),
        ];
    }

    private List<BlocoDaMemoria> Cenarios() =>
    [
        Regra("Cenários definidos na auditoria de tesouraria de 25/09/2026. O Base é o padrão da tela. A simulação (atraso da SOP, adiar, antecipar) vale para qualquer cenário."),
        Tabela(
            ["Cenário", "Gasto/semana", "Medição/mês", "Atrasados", "Pior semana", "Em " + Dm(caixa.Fim)],
            CenarioDeCaixa.Todos.Select(c =>
            {
                var r = caixa.Projetar(simulacao with { Premissas = c.Premissas }, true);
                var o = c.Premissas;
                var quais = o.Atrasados == PagamentoDeAtrasados.MaisDeTrintaDias ? "> 30 dias" : "todos";
                return new[]
                {
                    c.Nome + (c == simulacao.Cenario ? " ◂" : string.Empty), Brl(r.GastoMedio),
                    $"R$ {TextosDaTesouraria.Milhoes(o.Medicao)} mi",
                    o.Atrasados == PagamentoDeAtrasados.Nenhum ? "rolam" : $"{quais} em {o.Semanas} sem.",
                    $"{Brl(r.Menor)} (sem. {r.SemanaDoMenor + 1})", Brl(r.Saldo[Semanas - 1]),
                };
            }),
            0, 5),
        Aviso("Fora da conta: reajustes a receber (sem data, a não ser que ligue na simulação), crédito novo e compromissos anotados só na planilha do financeiro."),
    ];
}
