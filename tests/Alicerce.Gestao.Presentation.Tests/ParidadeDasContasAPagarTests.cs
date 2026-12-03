using System.Globalization;
using System.Text.Json;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Mesma entrada, mesma saída de frontend/src/paginas/contaspagar/desenho.ts. O arquivo é gerado por
/// tests/Paridade/gerar-contaspagar.mjs, que roda o desenho original sobre dados sintéticos.
/// </summary>
public class ParidadeDasContasAPagarTests
{
    private static readonly JsonDocument Paridade =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "contaspagar.json")));

    private static readonly ModeloDasContasAPagar Modelo = new(Ler(Paridade.RootElement.GetProperty("dados")));

    public static TheoryData<int> CasosDaAgenda() => Indices(divida: false);

    public static TheoryData<int> CasosDaDivida() => Indices(divida: true);

    [Theory]
    [MemberData(nameof(CasosDaAgenda))]
    public void Agenda_com_os_mesmos_numeros_e_textos_da_web(int indice)
    {
        var caso = Paridade.RootElement.GetProperty("casos")[indice];
        var estado = LerAgenda(caso.GetProperty("estado"));
        var analise = new AnaliseDaAgenda(Modelo, estado);
        var textos = new TextosDaAgenda(Modelo, analise);
        var retrato = caso.GetProperty("retrato");

        Assert.Equal(S(retrato, "manchete"), textos.Manchete);
        Assert.Equal(S(caso, "mancheteTitulo"), textos.DetalheDaManchete);

        var cartoes = textos.Cartoes();
        foreach (var (esperado, obtido) in retrato.GetProperty("cartoes").EnumerateArray().Zip(cartoes))
        {
            Assert.Equal(S(esperado, "rot"), obtido.Rotulo);
            Assert.Equal(S(esperado, "val"), obtido.Valor);
            Assert.Equal(S(esperado, "ctx"), obtido.Contexto);
            Assert.Equal(esperado.TryGetProperty("cor", out _), obtido.EmAviso);
        }

        Assert.Equal(S(caso, "ka4"), cartoes[3].Nota);

        if (estado.Periodo == Periodos.Vencidos)
        {
            ConferirVencidos(caso, analise, textos);
        }
        else
        {
            var (baldes, unidade) = analise.Baldes();
            Assert.Equal(S(caso, "tituloGrafico"), TextosDaAgenda.TituloDoGrafico(unidade));
            Assert.Equal(S(caso, "caixa"), textos.AvisoDoCaixa(baldes, unidade));
            var barras = caso.GetProperty("barras").EnumerateArray().ToList();
            Assert.Equal(barras.Count, baldes.Count);
            foreach (var (esperada, balde) in barras.Zip(baldes))
            {
                var dica = Textos(esperada).Where(t => !t.StartsWith("Clique", StringComparison.Ordinal)).ToList();
                Assert.Equal(dica, Dica(TextosDaAgenda.DetalheDoBalde(balde, unidade)));
            }
        }

        Assert.Equal(S(caso, "resumoOnde").Replace("clique", "toque", StringComparison.Ordinal), textos.ResumoDeOnde);
        ConferirOnde(caso.GetProperty("onde"), estado, analise, textos);
        ConferirTabela(caso, analise, textos);
    }

    [Theory]
    [MemberData(nameof(CasosDaDivida))]
    public void Divida_com_os_mesmos_numeros_e_textos_da_web(int indice)
    {
        var caso = Paridade.RootElement.GetProperty("casos")[indice];
        var analise = new AnaliseDaDivida(Modelo, LerDivida(caso.GetProperty("estado")));
        var textos = new TextosDaDivida(Modelo, analise);
        var retrato = caso.GetProperty("retrato");

        Assert.Equal(S(retrato, "manchete"), textos.Manchete);
        Assert.Equal(S(caso, "mancheteTitulo"), textos.DetalheDaManchete);

        List<IndicadorViewModel> indicadores = [textos.DividaTotal(), textos.LimiteBancario(), .. textos.DemaisIndicadores()];
        var cartoes = retrato.GetProperty("cartoes").EnumerateArray().ToList();
        Assert.Equal(cartoes.Count, indicadores.Count);
        foreach (var (esperado, obtido) in cartoes.Zip(indicadores))
        {
            Assert.Equal(S(esperado, "rot"), obtido.Rotulo);
            Assert.Equal(S(esperado, "val"), obtido.Valor);
            Assert.Equal(S(esperado, "ctx"), obtido.Contexto);
            Assert.Equal(esperado.TryGetProperty("cor", out _), obtido.EmAviso);
        }

        var meses = analise.Meses();
        Assert.Equal(S(caso, "tituloParcelas"), textos.TituloDasParcelas(meses));
        var parcelas = retrato.GetProperty("parcelas").EnumerateArray().ToList();
        Assert.Equal(parcelas.Count, meses.Count);
        foreach (var (esperado, mes) in parcelas.Zip(meses))
        {
            Igual(esperado.GetProperty("pe"), mes.EmprestimosPagos);
            Igual(esperado.GetProperty("pf"), mes.FinanciamentosPagos);
            Igual(esperado.GetProperty("fe"), mes.EmprestimosAPagar);
            Igual(esperado.GetProperty("ff"), mes.FinanciamentosAPagar);
        }

        var credores = analise.Credores();
        var daWeb = retrato.GetProperty("credores").EnumerateArray().ToList();
        Assert.Equal(daWeb.Select(c => S(c, "rot")), credores.Select(c => c.Credor));
        foreach (var (esperado, credor) in daWeb.Zip(credores))
        {
            Igual(esperado.GetProperty("emp"), credor.Emprestimos);
            Igual(esperado.GetProperty("fin"), credor.Financiamentos);
            Igual(esperado.GetProperty("lim"), credor.Limite);
        }

        Assert.Equal(S(caso, "resumoJuros"), textos.ResumoDosJuros);
        var juros = analise.ComJuros();
        foreach (var (esperado, contrato) in retrato.GetProperty("juros").EnumerateArray().Zip(juros))
        {
            Igual(esperado.GetProperty("juros"), contrato.Juros, 1e-6);
            Igual(esperado.GetProperty("saldo"), contrato.SaldoDevedor, 1e-6);
        }

        Assert.Equal(S(caso, "tituloContratos"), textos.TituloDosContratos);
        List<ItemDeContrato> linhas = [.. analise.Tabela().Select(TextosDaDivida.Linha)];
        if (textos.LinhaDoLimite() is { } limite)
        {
            linhas.Add(limite);
        }

        var tabela = caso.GetProperty("tabela").EnumerateArray().Select(l => Textos(l.GetProperty("celulas"))).ToList();
        Assert.Equal(tabela.Count, linhas.Count);
        foreach (var (esperada, l) in tabela.Zip(linhas))
        {
            Assert.Equal(esperada, [l.Credor, l.Contrato, l.Tipo, l.Parcela, l.Pagas, l.Taxa, l.SaldoDevedor, l.APagar, l.Proxima]);
        }
    }

    private static void ConferirVencidos(JsonElement caso, AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        var credores = analise.VencidosPorCredor(analise.DoPeriodo);
        var linhas = caso.GetProperty("vencidos").EnumerateArray().ToList();
        var maiores = credores.Take(TextosDaAgenda.CredoresVencidosNaTela).ToList();
        Assert.Equal(linhas.Count, maiores.Count);
        foreach (var (esperada, credor) in linhas.Zip(maiores))
        {
            List<string> celulas =
            [
                textos.NomeNoMapa(credor.Credor),
                .. credor.Faixas.Select(v => v == 0 ? string.Empty : Domain.Comum.Moeda.Compacto(v)),
                Domain.Comum.Moeda.Compacto(credor.Total),
            ];
            Assert.Equal(Textos(esperada.GetProperty("celulas")), celulas);
            var detalhe = textos.DetalheDoVencido(credor);
            // Os outros nomes no ERP, que na web são o title do nome, no celular vêm junto da explicação.
            Assert.StartsWith(string.Concat(Textos(esperada.GetProperty("dica"))), string.Concat(Dica(detalhe)) + detalhe.Nota, StringComparison.Ordinal);
        }

        Assert.Equal(S(caso, "rodapeVencidos"), credores.Count == 0 ? string.Empty : TextosDaAgenda.RodapeDosVencidos(credores));
    }

    private static void ConferirOnde(JsonElement onde, EstadoDaAgenda estado, AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        var itens = onde.GetProperty("itens").EnumerateArray().ToList();
        if (estado.Dimensao == "r")
        {
            var obras = analise.Obras();
            Assert.Equal(itens.Count, Math.Min(itens.Count, obras.Count));
            foreach (var (esperado, obra) in itens.Zip(obras))
            {
                Assert.Equal(S(esperado, "nome"), Domain.Comum.Texto.Apelido(obra.Obra.Contrato));
                Assert.Equal(S(esperado, "valor"), TextosDaAgenda.Cobertura(obra));
                var detalhe = TextosDaAgenda.DetalheDaObra(obra);
                var dica = string.Concat(Textos(esperado.GetProperty("dica")));
                // Os centros, que na web são o title do nome, no celular vêm junto da explicação.
                Assert.StartsWith(dica, string.Concat(Dica(detalhe)) + detalhe.Nota, StringComparison.Ordinal);
            }

            return;
        }

        var partes = analise.ParaOndeVai(estado.Dimensao);
        for (var i = 0; i < itens.Count; i++)
        {
            Assert.Equal(S(itens[i], "nome"), textos.NomeDaParte(partes[i]));
            Assert.Equal(S(itens[i], "valor"), Domain.Comum.Moeda.Compacto(partes[i].Total) + textos.ParticipacaoDaParte(partes, i));
            var detalhe = textos.DetalheDaParte(partes, i);
            var dica = Textos(itens[i].GetProperty("dica"));
            var obtida = Dica(detalhe);
            if (estado.Dimensao == "f")
            {
                // Divergência intencional (docs/telas/contaspagar.md): na web a dica lê o acumulador depois do laço e
                // repete em toda linha a soma das linhas à vista; aqui vale o acumulado até a linha, como no rótulo.
                var nome = dica[^1][..dica[^1].LastIndexOf("somam", StringComparison.Ordinal)];
                Assert.StartsWith(nome, obtida[^1], StringComparison.Ordinal);
                Assert.EndsWith(textos.ParticipacaoDaParte(partes, i).Replace(" acum.", string.Empty, StringComparison.Ordinal), obtida[^1], StringComparison.Ordinal);
                dica.RemoveAt(dica.Count - 1);
                obtida.RemoveAt(obtida.Count - 1);
            }

            Assert.StartsWith(string.Concat(dica), string.Concat(obtida), StringComparison.Ordinal);
        }
    }

    private static void ConferirTabela(JsonElement caso, AnaliseDaAgenda analise, TextosDaAgenda textos)
    {
        var tabela = analise.Tabela();
        Assert.Equal(S(caso, "tituloTabela"), textos.TituloDaLista);
        var rodape = S(caso, "rodape").Replace(" · passe o mouse no credor para ver o CNPJ", string.Empty, StringComparison.Ordinal);
        Assert.StartsWith(TextosDaAgenda.Rodape(tabela), rodape, StringComparison.Ordinal);

        var linhas = caso.GetProperty("tabela").EnumerateArray()
            .Where(l => S(l, "classe") != "dia" && l.GetProperty("celulas").GetArrayLength() == 7).ToList();
        // A web mostra até 400 linhas; o celular virtualiza e mostra todas.
        Assert.Equal(linhas.Count, Math.Min(tabela.Count, 400));
        foreach (var (esperada, linha) in linhas.Zip(tabela))
        {
            var r = linha.Resumo;
            var celulas = Textos(esperada.GetProperty("celulas"));
            Assert.Equal(celulas[0], textos.Vencimento(r));
            Assert.Equal(celulas[1], r.Fornecedor);
            Assert.StartsWith(Domain.Comum.Texto.Reais(r.Valor), celulas[2], StringComparison.Ordinal);
            Assert.Equal(celulas[3], Domain.Comum.Texto.Apelido(r.Obra));
            Assert.Equal(celulas[4], r.Numero);
            Assert.Equal(celulas[5], Erps.Nome(r.Erp));
            Assert.Equal(celulas[6], r.Historico);
        }
    }

    private static List<string> Dica(Detalhe detalhe) => [detalhe.Titulo, .. detalhe.Linhas.Select(l => l.Rotulo + l.Valor)];

    private static TheoryData<int> Indices(bool divida) =>
    [
        .. Paridade.RootElement.GetProperty("casos").EnumerateArray().Select((c, i) => (c, i))
            .Where(x => (S(x.c.GetProperty("retrato"), "modo") == "divida") == divida).Select(x => x.i),
    ];

    private static string S(JsonElement e, string nome) => e.GetProperty(nome).GetString()!;

    private static List<string> Textos(JsonElement lista) => [.. lista.EnumerateArray().Select(t => t.GetString()!)];

    // A web soma em ponto flutuante: a folga cobre só o erro de representação (e a estimativa de taxa).
    private static void Igual(JsonElement esperado, decimal? obtido, double folga = 1e-9)
    {
        Assert.NotNull(obtido);
        var e = esperado.GetDouble();
        Assert.InRange((double)obtido.Value, e - (Math.Abs(e) * folga) - 1e-9, e + (Math.Abs(e) * folga) + 1e-9);
    }

    private static string? Opcional(JsonElement e, string nome) =>
        e.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String && v.GetString()!.Length > 0 ? v.GetString() : null;

    private static decimal? Numero(JsonElement e, string nome) =>
        e.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDecimal() : null;

    private static DateOnly? Data(JsonElement e, string nome) => Opcional(e, nome) is { } t ? Dia(t) : null;

    private static DateOnly Dia(string texto) => DateOnly.ParseExact(texto, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Ordenacao? Ordem(JsonElement e, string nome) =>
        e.TryGetProperty(nome, out var v) ? new(S(v, "k"), v.GetProperty("dir").GetInt32()) : null;

    private static EstadoDaAgenda LerAgenda(JsonElement e)
    {
        var padrao = new EstadoDaAgenda();
        return padrao with
        {
            Periodo = Opcional(e, "per") ?? padrao.Periodo,
            De = Data(e, "de"),
            Ate = Data(e, "ate"),
            DiaUtil = !e.TryGetProperty("util", out var util) || util.GetBoolean(),
            Filtros = new(
                Opcional(e, "erp"), Opcional(e, "obra"), Opcional(e, "grupo"), Opcional(e, "sub"), Opcional(e, "cred"),
                Opcional(e, "pri"), Opcional(e, "busca") ?? string.Empty, Numero(e, "vmin"), Numero(e, "vmax")),
            FaixaDeValor = Opcional(e, "faixaValor"),
            Dia = e.TryGetProperty("dia", out var d) ? new(Dia(S(d, "de")), Dia(S(d, "ate")), S(d, "rot")) : null,
            Dimensao = Opcional(e, "dim") ?? padrao.Dimensao,
            Ordem = Ordem(e, "ordA") ?? padrao.Ordem,
        };
    }

    private static EstadoDaDivida LerDivida(JsonElement e)
    {
        var padrao = new EstadoDaDivida();
        return padrao with { Tipo = Opcional(e, "dtipo"), Credor = Opcional(e, "dcred"), Ordem = Ordem(e, "ordD") ?? padrao.Ordem };
    }

    private static DadosDasContasAPagar Ler(JsonElement d)
    {
        IEnumerable<JsonElement> Lista(string nome) => d.GetProperty(nome).EnumerateArray();
        static CreditoNoCaixa Credito(JsonElement c) => new(S(c, "f"), Dia(S(c, "d")), c.GetProperty("v").GetDecimal());
        var caixa = d.GetProperty("caixa");
        return new(
            Dia(S(d, "hoje")),
            [
                .. Lista("t").Select(x => new Titulo(
                    Dia(S(x, "d")), x.GetProperty("v").GetDecimal(), S(x, "f"), S(x, "c"), S(x, "g"), S(x, "s"), S(x, "n"),
                    S(x, "h"), S(x, "e"), S(x, "doc"), Opcional(x, "empresa") ?? string.Empty,
                    Opcional(x, "chave_documento") ?? string.Empty, Opcional(x, "chave_obrigacao") ?? string.Empty,
                    Opcional(x, "ge"), x.TryGetProperty("cr", out var cr) ? Credito(cr) : null)),
            ],
            [.. Lista("div_paga").Select(x => new PagamentoDeDivida(Dia(S(x, "m") + "-01"), S(x, "f"), S(x, "g"), x.GetProperty("v").GetDecimal()))],
            [.. Lista("creditos").Select(Credito)],
            [
                .. Lista("limites").Select(x => new LimiteBancario(
                    S(x, "b"), S(x, "emp"), x.GetProperty("lim").GetDecimal(), x.GetProperty("uso").GetDecimal(), Dia(S(x, "d")))),
            ],
            new(caixa.GetProperty("em_conta").GetDecimal(), caixa.GetProperty("folga").GetDecimal(), Data(caixa, "d")),
            d.GetProperty("recebido_12m").GetDecimal(),
            [
                .. Lista("obras").Select(x => new ObraAReceber(
                    S(x, "contrato"), Textos(x.GetProperty("centros")), x.GetProperty("a_receber").GetDecimal())),
            ],
            [.. Lista("centros_excluidos").Select(x => x.GetString()!)]);
    }
}
