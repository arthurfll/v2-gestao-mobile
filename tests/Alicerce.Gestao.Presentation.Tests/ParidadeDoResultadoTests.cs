using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Infrastructure.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Resultado das obras, comparado com o que o <c>montarResultado</c> original da web escreve sobre dados sintéticos
/// (tests/Paridade/gerar-resultado.mjs), passando pelo mapeamento de produção.
/// </summary>
public class ParidadeDoResultadoTests
{
    private static readonly string Texto =
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "resultado.json"));

    private static readonly JsonElement Arquivo = JsonDocument.Parse(Texto).RootElement;

    public static TheoryData<string> Cenarios(string especie) =>
        [.. Arquivo.GetProperty("cenarios").EnumerateArray()
            .Where(c => Especie(c) == especie)
            .Select(c => c.GetProperty("nome").GetString()!)];

    [Theory]
    [MemberData(nameof(Cenarios), "obras")]
    public async Task Obras_em_execucao(string nome)
    {
        var (tela, web) = await Abrir(nome);
        Topo(web, tela);
        var painel = tela.Lista!;
        var eco = Cenario(nome).GetProperty("tipo").GetString() == "eco";

        Assert.Equal(T(web, "titulo"), painel.Titulo);
        Assert.Equal(T(web, "nota"), painel.Nota);
        var linhas = Itens(web.GetProperty("tabela"), "linhas");
        Assert.Equal(linhas.Count, painel.Itens.Count);
        foreach (var (linha, item) in linhas.Zip(painel.Itens))
        {
            var c = Textos(linha, "celulas");
            Assert.Equal(T(linha, "nome"), item.Titulo);
            Assert.Equal<string>(Textos(linha, "marcas"), item.Etiquetas.Select(e => e.Texto).ToList());
            Assert.Equal(c[3], item.Valor);
            Assert.Equal(c[^1], item.NotaDoValor);
            Assert.Equal($"{(eco ? "Medido" : "Recebido")} {c[6]} · {(eco ? "custo" : "pago")} {c[7]}", item.Subtitulo);
            Assert.Equal(
                $"Executado {c[1]} · últimos 3 meses {c[4]} · depois do escritório {c[5]}" + (eco ? $" · equip. próprio {c[8]}" : string.Empty),
                item.Complemento);
            Barra(linha.GetProperty("barra"), item);

            var dica = Textos(linha, "dica");
            Assert.Equal(dica[0], item.Detalhe!.Titulo);
            Assert.Equal<string>(dica.Skip(1).Where(d => d.Contains('|')).ToList(), Linhas(item.Detalhe));
            var notasDaWeb = dica.Skip(1).Where(d => !d.Contains('|')).ToList();
            var notas = item.Detalhe.Nota!.Split('\n').Where(n => !n.StartsWith("⚠ últimos 3 meses", StringComparison.Ordinal)).ToList();
            Assert.Equal<string>(notasDaWeb[..^1], notas[..^1]);
            Assert.StartsWith(notas[^1].TrimEnd('.'), notasDaWeb[^1], StringComparison.Ordinal);
        }

        var total = Textos(web.GetProperty("tabela"), "total");
        Assert.Equal(total[3], painel.Total.Valor);
        Assert.Equal(total[^1], painel.Total.NotaDoValor);
        Assert.Equal($"{(eco ? "Medido" : "Recebido")} {total[6]} · {(eco ? "custo" : "pago")} {total[7]}", painel.Total.Subtitulo);
        Assert.Equal($"depois do escritório {total[5]}" + (eco ? $" · equip. próprio {total[8]}" : string.Empty), painel.Total.Complemento);
    }

    [Theory]
    [MemberData(nameof(Cenarios), "final")]
    public async Task Obras_finalizadas(string nome)
    {
        var (tela, web) = await Abrir(nome);
        Topo(web, tela);
        var painel = tela.Lista!;
        var eco = Cenario(nome).GetProperty("tipo").GetString() == "eco";

        Assert.Equal(T(web, "titulo"), painel.Titulo);
        var linhas = Itens(web.GetProperty("tabela"), "linhas");
        Assert.Equal(linhas.Count, painel.Itens.Count);
        foreach (var (linha, item) in linhas.Zip(painel.Itens))
        {
            var c = Textos(linha, "celulas");
            Assert.Equal(c[0], item.Titulo);
            Assert.Equal($"{c[1]} · última medição {c[2]}", item.Subtitulo);
            Assert.Equal($"{(eco ? "Medido" : "Recebido")} {c[3]} · {(eco ? "custo" : "pago")} {c[4]}", item.Complemento);
            Assert.Equal(c[5], item.Valor);
            Assert.Equal(c[6], item.NotaDoValor);
            if (!eco)
            {
                Assert.Equal<string>(
                    c[7] == "—" ? [] : [$"a receber hoje {c[7]}"], item.Etiquetas.Select(e => e.Texto).ToList());
            }

            var dica = Textos(linha, "dica");
            Assert.Equal<string>(dica.Skip(1).Where(d => d.Contains('|')).ToList(), Linhas(item.Detalhe!));
        }

        var total = Textos(web.GetProperty("tabela"), "total");
        Assert.Equal(total[5], painel.Total.Valor);
        Assert.Equal(total[6], painel.Total.NotaDoValor);
    }

    [Theory]
    [MemberData(nameof(Cenarios), "geral")]
    public async Task Empresa(string nome)
    {
        var (tela, web) = await Abrir(nome);
        Topo(web, tela);
        var painel = tela.Empresa!;
        var eco = Cenario(nome).GetProperty("tipo").GetString() == "eco";

        Assert.Equal(T(web, "titulo"), painel.Titulo);
        Assert.Equal(T(web, "sub"), painel.Subtitulo);
        Assert.Equal(T(web, "nota"), painel.Nota);
        Assert.Equal(T(web, "tituloMeses"), painel.TituloDosMeses);

        var cascata = Dicas(web, "cascata");
        Assert.Equal(cascata.Count, painel.Cascata.Count);
        foreach (var (dica, passo) in cascata.Zip(painel.Cascata))
        {
            Assert.Equal(dica[0], passo.Titulo);
            Assert.Equal<string>(dica.Skip(1).ToList(), Linhas(passo.Detalhe!));
        }

        var meses = Dicas(web, "meses");
        Assert.Equal(meses.Count, painel.Meses.Colunas.Count);
        for (var i = 0; i < meses.Count; i++)
        {
            painel.SelecionarMesCommand.Execute(i);
            Dica(meses[i], painel.DetalheDoMes!);
        }

        var linhas = Itens(web.GetProperty("outros"), "linhas");
        Assert.Equal(linhas.Count, painel.Outras.Count);
        foreach (var (linha, item) in linhas.Zip(painel.Outras))
        {
            var c = Textos(linha, "celulas");
            Assert.Equal(c[0], item.Titulo);
            Assert.Equal(c[1], item.Subtitulo);
            Assert.Equal($"{(eco ? "Medido" : "Recebido")} {c[2]} · {(eco ? "custo" : "pago")} {c[3]}", item.Complemento);
            Assert.Equal(c[4], item.Valor);
            Assert.Equal(T(linha, "titulo"), item.Detalhe?.Nota ?? string.Empty);
        }
    }

    [Theory]
    [MemberData(nameof(Cenarios), "obra")]
    public async Task Detalhamento_de_uma_obra(string nome)
    {
        var (tela, web) = await Abrir(nome);
        Topo(web, tela);
        var painel = tela.Obra!;
        var eco = Cenario(nome).GetProperty("tipo").GetString() == "eco";
        var mensal = !painel.Acumulada;

        Assert.Equal(T(web, "titulo"), tela.Titulo);
        Assert.Equal<string>(Textos(web, "ficha"), painel.Ficha.ToList());
        Assert.Equal<string>(Textos(web, "avisos"), painel.Avisos.ToList());

        var curva = web.GetProperty("curva");
        Assert.Equal(T(curva, "titulo"), painel.TituloDaCurva);
        var legendas = Textos(curva, "legendas");
        Assert.Equal<string>(
            mensal ? legendas.Skip(1).ToList() : legendas.Take(2).ToList(),
            painel.LegendasDaCurva.Skip(mensal ? 1 : 0).Select(l => l.Rotulo).ToList());
        var meses = Dicas(curva, "dicas");
        for (var i = 0; i < meses.Count; i++)
        {
            painel.SelecionarMesDaCurvaCommand.Execute(i);
            Dica(meses[i], painel.DetalheDaCurva!);
        }

        Assert.Equal(meses.Count, mensal ? painel.Colunas.Colunas.Count : painel.Linhas.Rotulos.Count);

        Categorias(web.GetProperty("categorias"), painel);

        var caixa = web.GetProperty("caixa");
        Assert.Equal(T(caixa, "titulo"), painel.TituloDoCaixa);
        Assert.Equal(T(caixa, "sub"), painel.SobreOCaixa);
        var doCaixa = Dicas(caixa, "dicas");
        Assert.Equal(doCaixa.Count, painel.Caixa.Colunas.Count);
        for (var i = 0; i < doCaixa.Count; i++)
        {
            painel.SelecionarMesDoCaixaCommand.Execute(i);
            Dica(doCaixa[i], painel.DetalheDoCaixa!);
        }

        var fornecedores = web.GetProperty("fornecedores");
        if (painel.Fornecedores.Count > 0)
        {
            Assert.Equal(T(fornecedores, "sub"), painel.SobreOsFornecedores);
        }

        var linhas = Itens(fornecedores, "linhas");
        Assert.Equal(linhas.Count, painel.Fornecedores.Count);
        foreach (var (linha, item) in linhas.Zip(painel.Fornecedores))
        {
            Assert.Equal(T(linha, "nome"), item.Titulo);
            Assert.Equal(T(linha, "titulo"), $"{item.Detalhe!.Titulo} · {item.Subtitulo}");
            Assert.Equal(T(linha, "valor"), item.Valor);
            Assert.Equal(T(linha, "pct"), item.NotaDoValor);
            Assert.Equal(linha.GetProperty("grupo").GetBoolean(), item.TemEtiquetas);
        }

        var medicoes = web.GetProperty("medicoes");
        Assert.Equal(T(medicoes, "titulo"), painel.TituloDasMedicoes);
        Assert.Equal(T(medicoes, "sub"), painel.SobreAsMedicoes);
        if (painel.HaMaisMedicoes)
        {
            painel.AlternarMedicoesCommand.Execute(null);
        }

        var tabela = Itens(medicoes.GetProperty("tabela"), "linhas");
        Assert.Equal(tabela.Count, painel.Medicoes.Count);
        foreach (var (linha, item) in tabela.Zip(painel.Medicoes))
        {
            var c = Textos(linha, "celulas");
            // Sem número, a web deixa o lugar em branco; no cartão do celular vai um travessão.
            var bm = c[0] == "Reaj. " ? "Reaj. —"
                : c[0].StartsWith("Reaj. ", StringComparison.Ordinal) ? c[0]
                : "BM " + (c[0].Length > 0 ? c[0] : "—");
            Assert.Equal($"{bm} · {c[1]}", item.Titulo);
            Assert.Equal(c[2], item.Valor);
            Assert.Equal(c[3], item.Subtitulo);
            Assert.Equal(
                eco ? $"retenção {c[4]} · líquido {c[5]}" : $"recebido {c[4]} · dias para receber {c[5]}", item.Complemento);
        }
    }

    [Fact]
    public async Task Os_cenarios_cobrem_o_que_pode_divergir()
    {
        // Se o gabarito deixar de ter estes casos, a comparação passa a não provar nada.
        Assert.Contains("a conferir", Texto);
        Assert.Contains("sem medir há", Texto);
        Assert.Contains("margem não confiável", Texto);
        Assert.Contains("ainda sem as medições lançadas", Texto);
        var (tela, _) = await Abrir("eco obras tudo");
        Assert.True(tela.TemOcultas);
    }

    private static void Categorias(JsonElement web, PainelDaObra painel)
    {
        Assert.Equal(T(web, "titulo"), painel.TituloDasCategorias);
        Assert.Equal(T(web, "nota"), painel.NotaDasCategorias);
        var linhas = Itens(web, "linhas");
        var principais = linhas.Where(l => !l.GetProperty("sub").GetBoolean()).ToList();
        Assert.Equal(principais.Count, painel.Categorias.Count);
        var posicao = -1;
        var tipo = 0;
        foreach (var linha in linhas)
        {
            if (!linha.GetProperty("sub").GetBoolean())
            {
                var item = painel.Categorias[++posicao];
                tipo = 0;
                Assert.Equal(T(linha, "nome")[2..], item.Titulo);
                Assert.Equal(T(linha, "valor"), item.Valor);
                Assert.Equal(T(linha, "pct"), item.NotaDoValor);
                if (T(linha, "titulo").StartsWith("Retido", StringComparison.Ordinal))
                {
                    Assert.StartsWith(item.Detalhe!.Nota!, T(linha, "titulo"), StringComparison.Ordinal);
                }

                continue;
            }

            var detalhe = painel.Categorias[posicao].Detalhe!.Linhas[tipo++];
            Assert.Equal(T(linha, "nome"), detalhe.Rotulo);
            Assert.Equal($"{T(linha, "valor")} · {T(linha, "pct")}", detalhe.Valor);
        }
    }

    // A web posiciona a barra com left/width em %; aqui ela são três segmentos, o do meio colorido.
    private static void Barra(JsonElement web, ItemDeContratos item)
    {
        var estilo = T(web, "estilo");
        var largura = double.Parse(
            estilo.Split(';').Single(p => p.StartsWith("width:", StringComparison.Ordinal))[6..].TrimEnd('%'),
            CultureInfo.InvariantCulture);
        if (largura == 0)
        {
            Assert.Empty(item.Barra);
            return;
        }

        Assert.Equal(largura, (double)item.Barra[1].Valor * 100, 6);
        Assert.Equal(web.GetProperty("neutra").GetBoolean(), item.Barra[1].Hachurado);
    }

    private static void Topo(JsonElement web, ResultadoViewModel tela)
    {
        Assert.Equal(T(web, "manchete"), tela.Manchete);
        Assert.Equal(T(web, "periodo"), tela.TextoDoPeriodo);
        var cartoes = Itens(web, "cartoes");
        Assert.Equal(cartoes.Count, tela.Cartoes.Count);
        foreach (var (cartao, indicador) in cartoes.Zip(tela.Cartoes))
        {
            Assert.Equal(T(cartao, "rot"), indicador.Rotulo);
            Assert.Equal(T(cartao, "val"), indicador.Valor);
            Assert.Equal(T(cartao, "ctx"), indicador.Contexto);
            Assert.Equal(
                T(cartao, "tom") switch { "neg" => Tom.Alerta, "av" => Tom.Aviso, _ => Tom.Normal }, indicador.Tom);
            if (T(cartao, "titulo").Length > 0)
            {
                Assert.Equal(T(cartao, "titulo"), indicador.Detalhe?.Nota);
            }
        }
    }

    private static void Dica(IReadOnlyList<string> web, Detalhe detalhe)
    {
        Assert.Equal(web[0], detalhe.Titulo);
        Assert.Equal<string>(web.Skip(1).Where(d => d.Contains('|')).ToList(), Linhas(detalhe));
        Assert.Equal<string>(web.Skip(1).Where(d => !d.Contains('|')).ToList(), detalhe.Nota is { } nota ? [nota] : []);
    }

    private static List<string> Linhas(Detalhe detalhe) => [.. detalhe.Linhas.Select(l => $"{l.Rotulo}|{l.Valor}")];

    private static string Especie(JsonElement cenario)
    {
        if (cenario.TryGetProperty("obra", out _))
        {
            return "obra";
        }

        return cenario.GetProperty("vista").GetString()!;
    }

    private static JsonElement Cenario(string nome) =>
        Arquivo.GetProperty("cenarios").EnumerateArray().Single(c => c.GetProperty("nome").GetString() == nome);

    private static async Task<(ResultadoViewModel Tela, JsonElement Web)> Abrir(string nome)
    {
        var cenario = Cenario(nome);
        var origem = cenario.GetProperty("base").GetString()!;
        var tela = new ResultadoViewModel(new Fonte(Dados(origem)));
        await tela.AtivarAsync();
        Assert.Null(tela.Erro);

        // "tudo" é com "Mostrar todas"; a resposta restrita foi montada sem o filtro das ocultas.
        if (origem is "tudo" or "restrito")
        {
            tela.AlternarOcultasCommand.Execute(null);
        }

        var tipo = T(cenario, "tipo");
        Escolher(tela.Tipos, tipo == "eco" ? 0 : 1);
        var obra = cenario.TryGetProperty("obra", out var o) ? o.GetInt32() : (int?)null;
        var vista = obra is null ? T(cenario, "vista") : obra is 6 or 7 ? "final" : "obras";
        Escolher(tela.Vistas, vista == "obras" ? 0 : vista == "final" ? 1 : 2);
        if (obra is { } id)
        {
            tela.Lista!.Itens.Single(i => i.Chave == $"obra{id}").Acao!.Execute(null);
        }

        var periodo = T(cenario, "per");
        Escolher(tela.Periodos, Array.IndexOf(["tudo", "ano", "ant", "12m", "livre"], periodo));
        if (periodo == "livre")
        {
            tela.De = tela.OpcoesDeMes.Single(m => m.Chave == T(cenario, "de"));
            tela.Ate = tela.OpcoesDeMes.Single(m => m.Chave == T(cenario, "ate"));
        }

        if (obra is not null && T(cenario, "curva") == "mes")
        {
            Escolher(tela.Obra!.Curvas, 1);
        }

        return (tela, cenario.GetProperty("web"));
    }

    private static void Escolher(IReadOnlyList<Escolha> escolhas, int posicao) => escolhas[posicao].Escolher.Execute(null);

    // As variações da resposta são as mesmas que o gerador monta.
    private static string Dados(string origem)
    {
        var dados = JsonNode.Parse(Arquivo.GetProperty("dados").GetRawText())!.AsObject();
        if (origem == "legado")
        {
            dados.Remove("eventos_agg");
            dados.Remove("conciliacao");
        }

        if (origem == "restrito")
        {
            dados["restrito"] = true;
            var centros = dados["centros"]!.AsObject();
            foreach (var chave in centros.Where(c => c.Value![2] is null).Select(c => c.Key).ToList())
            {
                centros.Remove(chave);
            }

            foreach (var campo in new[] { "eco", "pago", "rec", "forn" })
            {
                var linhas = dados[campo]!.AsArray();
                for (var i = linhas.Count - 1; i >= 0; i--)
                {
                    if (!centros.ContainsKey(linhas[i]![0]!.GetValue<int>().ToString(CultureInfo.InvariantCulture)))
                    {
                        linhas.RemoveAt(i);
                    }
                }
            }
        }

        return dados.ToJsonString();
    }

    private static string T(JsonElement e, string nome) => e.GetProperty(nome).GetString()!;

    private static List<JsonElement> Itens(JsonElement e, string nome) => [.. e.GetProperty(nome).EnumerateArray()];

    private static List<string> Textos(JsonElement e, string nome) => [.. Itens(e, nome).Select(v => v.GetString()!)];

    private static List<List<string>> Dicas(JsonElement e, string nome) =>
        [.. Itens(e, nome).Select(d => d.EnumerateArray().Select(v => v.GetString()!).ToList())];

    private sealed class Fonte(string dados) : ILeitorDoResultado
    {
        public Task<Resultado<DadosDoResultado>> ObterAsync(CancellationToken cancelamento) =>
            Task.FromResult(Resultado<DadosDoResultado>.Ok(
                ResultadoApi.Mapear(JsonSerializer.Deserialize(dados, JsonDoResultado.Default.ResultadoDto)!)));
    }
}
