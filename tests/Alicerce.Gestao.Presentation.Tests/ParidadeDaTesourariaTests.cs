using System.Globalization;
using System.Text.Json;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;
using Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Mesma entrada, mesma saída de frontend/src/paginas/tesouraria/desenho.ts. O arquivo é gerado por
/// tests/Paridade/gerar-tesouraria.mjs, que roda o desenho original sobre dados sintéticos.
/// </summary>
public class ParidadeDaTesourariaTests
{
    private static readonly JsonDocument Paridade =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "tesouraria.json")));

    public static TheoryData<int> Casos() =>
        [.. Enumerable.Range(0, Paridade.RootElement.GetProperty("casos").GetArrayLength())];

    [Theory]
    [MemberData(nameof(Casos))]
    public async Task Mesmos_numeros_e_textos_da_web(int indice)
    {
        var caso = Paridade.RootElement.GetProperty("casos")[indice];
        var dados = Ler(Paridade.RootElement.GetProperty("bases").GetProperty(T(caso.GetProperty("base"))));
        var tela = new TesourariaViewModel(new LeitorFixo(dados));
        await tela.CarregarCommand.ExecuteAsync(null);
        Simular(tela, caso);

        Assert.Equal(T(caso.GetProperty("manchete")), (tela.Simulando ? "SIMULAÇÃO" + tela.Terminos : string.Empty) + tela.Manchete);
        Assert.Equal(T(caso.GetProperty("carimbo")), tela.Carimbo);

        var titulos = caso.GetProperty("titulos");
        Assert.Equal(T(titulos.GetProperty("proj")), tela.TituloDaProjecao);
        Assert.Equal(T(titulos.GetProperty("banc")), tela.TituloDosBancos);
        Assert.Equal(T(titulos.GetProperty("ponte")), tela.TituloDaCascata);
        Assert.Equal(T(titulos.GetProperty("mes")), tela.TituloDoMes);
        Assert.Equal(T(titulos.GetProperty("dest")), tela.TituloDoDestino);
        Assert.Equal(T(caso.GetProperty("subMes")), tela.SubtituloDoMes);

        Cartoes(tela, caso);
        Projecao(tela, caso);
        Listas(tela, caso);
        Controles(tela, caso);

        var caixa = new ProjecaoDeCaixa(dados);
        var simulacao = Simulacao(caso);
        Numeros(caso.GetProperty("p"), caixa.Projetar(simulacao, false));
        Numeros(caso.GetProperty("t"), caixa.Projetar(simulacao, true));
        Assert.Equal(T(caso.GetProperty("premissas")), TextosDaTesouraria.Premissas(simulacao));

        var memoria = new MemoriaDaTesouraria(
            caixa, simulacao, caixa.Projetar(simulacao, false), caixa.Projetar(simulacao, true));
        var abas = caso.GetProperty("memoria").EnumerateArray().ToList();
        for (var i = 0; i < abas.Count; i++)
        {
            Assert.Equal(T(abas[i].GetProperty("sub")), $"Cenário {TextosDaTesouraria.NomeDoCenario(simulacao)}: {TextosDaTesouraria.Premissas(simulacao)}");
            Blocos(abas[i].GetProperty("corpo"), memoria.Montar((AbaDaMemoria)i));
        }

        Blocos(caso.GetProperty("semana4").GetProperty("corpo"), memoria.Montar(AbaDaMemoria.Semana, 3));
    }

    private static string T(JsonElement e) => e.GetString()!;

    private static IEnumerable<JsonElement> Itens(JsonElement e, string nome) => e.GetProperty(nome).EnumerateArray();

    private static void Cartoes(TesourariaViewModel tela, JsonElement caso)
    {
        var cartoes = Itens(caso, "cartoes").ToList();
        Assert.Equal(cartoes.Count, tela.Cartoes.Count);
        for (var i = 0; i < cartoes.Count; i++)
        {
            var obtido = tela.Cartoes[i];
            Assert.Equal(T(cartoes[i].GetProperty("rot")), obtido.Rotulo);
            Assert.Equal(T(cartoes[i].GetProperty("val")), obtido.Valor);
            // No terceiro cartão o contexto da web é a própria legenda das faixas.
            Assert.Equal(T(cartoes[i].GetProperty("ctx")), i == 2 ? string.Concat(obtido.Legendas.Select(l => l.Rotulo)) : obtido.Contexto);
        }

        var faixas = Itens(caso, "faixas").ToList();
        for (var i = 0; i < faixas.Count; i++)
        {
            // A última linha da dica da web é o convite ao clique, que no celular é um botão.
            Dica(faixas[i].EnumerateArray().SkipLast(1), tela.Cartoes[2].Detalhes[i]);
        }

        Dica(caso.GetProperty("estoque").EnumerateArray(), tela.Cartoes[4].Detalhes[0]);
    }

    private static void Dica(IEnumerable<JsonElement> web, params Detalhe[] detalhes)
    {
        var esperado = web.Select(l => string.Join('|', l.EnumerateArray().Skip(1).Select(T))).ToList();
        var obtido = detalhes.SelectMany(d => new[] { d.Titulo }
            .Concat(d.Linhas.Select(l => $"{l.Rotulo}|{l.Valor}"))
            .Concat(d.Nota is null ? [] : [d.Nota])).ToList();
        Assert.Equal(esperado, obtido);
    }

    private static void Projecao(TesourariaViewModel tela, JsonElement caso)
    {
        var textos = Itens(caso, "textos").Select(T).ToList();
        Assert.Contains(tela.Grafico.TextoDoMenor, textos);
        Assert.Contains(tela.Grafico.FimNoErp, textos);
        Assert.Contains(tela.Grafico.FimNoCenario, textos);
        foreach (var semana in Itens(caso, "semanas"))
        {
            var k = semana.GetProperty("indice").GetInt32();
            tela.SelecionarSemanaCommand.Execute(k);
            var web = semana.GetProperty("dica").EnumerateArray().ToList();
            // Na semana projetada, a dica da web termina com o convite ao clique.
            Dica(k < tela.Grafico.Realizadas ? web : web.SkipLast(1), [.. tela.DetalhesDaSemana]);
            tela.SelecionarSemanaCommand.Execute(k);
        }
    }

    private static void Listas(TesourariaViewModel tela, JsonElement caso)
    {
        var cascata = Itens(caso, "cascata").ToList();
        Assert.Equal(cascata.Count, tela.Cascata.Count);
        foreach (var (web, linha) in cascata.Zip(tela.Cascata))
        {
            Assert.Equal(T(web[0][1]), linha.Nome);
            Assert.Equal(T(web[1][2]), linha.Valor.TrimStart('+'));
        }

        var meses = Itens(caso, "meses").ToList();
        Assert.Equal(meses.Count, tela.Meses.Count);
        foreach (var (web, linha) in meses.Zip(tela.Meses))
        {
            Dica(web.EnumerateArray(), linha.Detalhe!);
        }

        var bancos = Itens(caso, "bancos").ToList();
        Assert.Equal(bancos.Count, tela.Bancos.Count);
        foreach (var (web, linha) in bancos.Zip(tela.Bancos))
        {
            // O cadeado da web vira a palavra "bloqueado".
            Assert.Equal(T(web[0]).Replace(" 🔒", " · bloqueado", StringComparison.Ordinal), linha.Nome);
            Assert.Equal(T(web[1]), linha.Valor);
        }

        Assert.Equal(T(caso.GetProperty("rodapeBancos")).Replace("🔒 ", string.Empty, StringComparison.Ordinal), tela.RodapeDosBancos);
        Assert.Equal(Itens(caso, "destinos").Select(T), tela.Destinos.Select(d => d.Nome + d.Valor));
    }

    private static void Controles(TesourariaViewModel tela, JsonElement caso)
    {
        Assert.Equal(Itens(caso, "fins").Select(T), tela.Controles.Fins.Select(f => f.Texto));
        Assert.Equal(Itens(caso, "obras").Select(T), tela.Controles.Obras.Select(o => o.Rotulo));
    }

    private static string? Campo(JsonElement caso, string nome) =>
        caso.TryGetProperty(nome, out var v) ? v.ValueKind == JsonValueKind.String ? v.GetString() : v.GetRawText() : null;

    private static int Numero(string texto) => int.Parse(texto, CultureInfo.InvariantCulture);

    private static PagamentoDeAtrasados Atrasados(string chave) => chave switch
    {
        "nenhum" => PagamentoDeAtrasados.Nenhum,
        "30" => PagamentoDeAtrasados.MaisDeTrintaDias,
        _ => PagamentoDeAtrasados.Todos,
    };

    // Pelos mesmos controles que a pessoa usa.
    private static void Simular(TesourariaViewModel tela, JsonElement caso)
    {
        var c = tela.Controles;
        void Tocar(IEnumerable<Ficha> fichas, string rotulo) => fichas.Single(f => f.Rotulo == rotulo).Escolher.Execute(null);
        if (Campo(caso, "cenario") is { } cenario)
        {
            Tocar(tela.Cenarios, cenario);
        }

        if (Campo(caso, "atraso") is { } atraso)
        {
            Tocar(c.Atrasos, atraso + "d");
        }

        if (Campo(caso, "adiar") is { } adiar)
        {
            Tocar(c.Adiamentos, adiar + "sem");
        }

        if (Campo(caso, "antec") is { } antec)
        {
            Tocar(c.Antecipacoes, antec + "%");
        }

        if (Campo(caso, "tx") is { } tx)
        {
            c.Juros = c.OpcoesDeJuros.Single(o => o.Chave == tx);
        }

        if (Campo(caso, "reaj") is not null)
        {
            c.Reajustes = true;
        }

        if (Campo(caso, "med") is { } med)
        {
            c.MedicaoPorMes = med;
        }

        if (Campo(caso, "mesesDeGasto") is { } meses)
        {
            c.Base = c.Bases.Single(o => o.Chave == meses);
        }

        if (Campo(caso, "atr") is { } atr)
        {
            c.Atrasados = c.OpcoesDeAtrasados.Single(o => o.Chave == Atrasados(atr).ToString());
        }

        if (Campo(caso, "nsem") is { } nsem)
        {
            c.Semanas = c.OpcoesDeSemanas.Single(o => o.Chave == nsem);
        }

        foreach (var f in Pedidos(caso))
        {
            c.Obra = c.Obras.Single(o => o.Chave == T(f.GetProperty("obra")));
            c.TerminaEm = DateTime.ParseExact(T(f.GetProperty("data")), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            c.TiraMedicao = f.GetProperty("receita").GetBoolean();
            c.Pagamento = c.Pagamentos.Single(o => o.Chave == f.GetProperty("pagto").GetRawText());
            c.Desmobilizacao = T(f.GetProperty("desmob"));
            c.AdicionarFimCommand.Execute(null);
        }
    }

    private static SimulacaoDeCaixa Simulacao(JsonElement caso)
    {
        var s = SimulacaoDeCaixa.Padrao;
        var p = CenarioDeCaixa.Todos.FirstOrDefault(c => c.Nome == Campo(caso, "cenario"))?.Premissas ?? s.Premissas;
        p = p with
        {
            Medicao = Campo(caso, "med") is { } med ? LeitorDeNumero.Ler(med)!.Value : p.Medicao,
            Base = Campo(caso, "mesesDeGasto") is { } m ? Numero(m) : p.Base,
            Atrasados = Campo(caso, "atr") is { } a ? Atrasados(a) : p.Atrasados,
            Semanas = Campo(caso, "nsem") is { } n ? Numero(n) : p.Semanas,
        };
        return s with
        {
            Premissas = p,
            AtrasoDias = Numero(Campo(caso, "atraso") ?? "0"),
            AdiarSemanas = Numero(Campo(caso, "adiar") ?? "0"),
            AnteciparPorcento = Numero(Campo(caso, "antec") ?? "0"),
            JurosAoMes = decimal.Parse(Campo(caso, "tx") ?? "2.5", CultureInfo.InvariantCulture),
            Reajustes = Campo(caso, "reaj") is not null,
            Fins = [.. Pedidos(caso).Select(f => new FimDeObra(
                T(f.GetProperty("obra")), Dia(f.GetProperty("data")), f.GetProperty("receita").GetBoolean(),
                f.GetProperty("pagto").GetInt32(), (LeitorDeNumero.Ler(T(f.GetProperty("desmob"))) ?? 0) * 1_000))],
        };
    }

    private static IEnumerable<JsonElement> Pedidos(JsonElement caso) =>
        caso.TryGetProperty("pedidos", out var p) ? p.EnumerateArray() : [];

    private static void Numeros(JsonElement web, ProjecaoDasSemanas obtido)
    {
        (string Nome, IReadOnlyList<decimal> Valores)[] series =
        [
            ("ent", obtido.Entradas), ("sai", obtido.Saidas), ("estS", obtido.GastoEstimado), ("estE", obtido.MedicaoEstimada),
            ("atr", obtido.Atrasados), ("saldo", obtido.Saldo), ("redS", obtido.GastoQueSai), ("redE", obtido.MedicaoQueSai),
            ("redL", obtido.LancadoQueSai), ("desm", obtido.Desmobilizacao),
        ];
        foreach (var (nome, valores) in series)
        {
            var esperados = web.GetProperty(nome).EnumerateArray().ToList();
            Assert.Equal(esperados.Count, valores.Count);
            foreach (var (e, o) in esperados.Zip(valores))
            {
                Igual(e, o);
            }
        }

        Igual(web.GetProperty("min"), obtido.Menor);
        Igual(web.GetProperty("venc"), obtido.TotalDeAtrasados);
        Igual(web.GetProperty("B"), obtido.GastoMedio);
        Assert.Equal(web.GetProperty("iMin").GetInt32(), obtido.SemanaDoMenor);
    }

    // A web soma em ponto flutuante: a folga cobre só o erro de representação.
    private static void Igual(JsonElement esperado, decimal obtido)
    {
        var e = esperado.GetDouble();
        Assert.InRange((double)obtido, e - (Math.Abs(e) * 1e-9) - 1e-6, e + (Math.Abs(e) * 1e-9) + 1e-6);
    }

    private static void Blocos(JsonElement web, IReadOnlyList<BlocoDaMemoria> obtidos)
    {
        var esperados = web.EnumerateArray().ToList();
        Assert.Equal(esperados.Count, obtidos.Count);
        foreach (var (e, o) in esperados.Zip(obtidos))
        {
            switch (o)
            {
                case TituloDeBloco t:
                    Assert.Equal(T(e.GetProperty("titulo")), t.Texto);
                    break;
                case NotaDeBloco n:
                    Assert.Equal(T(e.GetProperty("nota")), n.Texto);
                    Assert.Equal(T(e.GetProperty("tipo")), n.Tipo.ToString());
                    break;
                case ContaDeBloco c:
                    Assert.Equal(
                        Itens(e, "conta").Select(l => $"{T(l[0])}|{T(l[1])}|{l[2].GetBoolean()}"),
                        c.Linhas.Select(l => $"{l.Rotulo}|{l.Valor}|{l.Total}"));
                    break;
                case TabelaDeBloco t:
                    Assert.Equal(Itens(e, "cab").Select(T), t.Cabecalho);
                    Assert.Equal(
                        Itens(e, "linhas").Select(l => string.Join('|', l.EnumerateArray().Select(T))),
                        t.Linhas.Select(l => string.Join('|', l)));
                    var total = e.GetProperty("total");
                    Assert.Equal(
                        total.ValueKind == JsonValueKind.Null ? null : string.Join('|', total.EnumerateArray().Select(T)),
                        t.Total is null ? null : string.Join('|', t.Total));
                    Assert.Equal(e.GetProperty("destaque").GetInt32(), t.Destaque);
                    break;
                default:
                    Assert.Fail("Bloco desconhecido.");
                    break;
            }
        }
    }

    private static DateOnly Dia(JsonElement e) => DateOnly.ParseExact(T(e), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DateOnly Mes(JsonElement e) => DateOnly.ParseExact(T(e) + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);

    // O mapeamento é o de produção: o mesmo que lê a API.
    private static DadosDaTesouraria Ler(JsonElement d) =>
        TesourariaApi.Mapear(d.Deserialize(JsonDaTesouraria.Default.TesourariaDto)!);

    private sealed class LeitorFixo(DadosDaTesouraria dados) : ILeitorDaTesouraria
    {
        public Task<Resultado<DadosDaTesouraria>> ObterAsync(CancellationToken cancelamento) =>
            Task.FromResult(Resultado<DadosDaTesouraria>.Ok(dados));
    }
}
