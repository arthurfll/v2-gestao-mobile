using System.Globalization;
using System.Text.Json;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Mesma entrada, mesma saída de frontend/src/paginas/fluxo/desenho.ts. O arquivo é gerado por
/// tests/Paridade/gerar-fluxo.mjs, que roda o desenho original sobre dados sintéticos.
/// </summary>
public class ParidadeDoFluxoTests
{
    private static readonly JsonDocument Paridade =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "fluxo.json")));

    private static readonly ModeloDoFluxo Modelo = new(Ler(Paridade.RootElement.GetProperty("dados")));

    public static TheoryData<int> Casos() =>
        [.. Enumerable.Range(0, Paridade.RootElement.GetProperty("casos").GetArrayLength())];

    [Theory]
    [MemberData(nameof(Casos))]
    public void Mesmos_numeros_e_textos_da_web(int indice)
    {
        var caso = Paridade.RootElement.GetProperty("casos")[indice];
        var estado = Estado(caso.GetProperty("passos"));
        var analise = new AnaliseDoFluxo(Modelo, estado);
        var textos = new TextosDoFluxo(analise);
        var web = caso.GetProperty("retrato");

        Assert.Equal(S(web, "manchete"), textos.Manchete);
        var cartoes = web.GetProperty("cartoes").EnumerateArray().ToList();
        var indicadores = textos.Indicadores();
        Assert.Equal(cartoes.Count, indicadores.Count);
        foreach (var (esperado, obtido) in cartoes.Zip(indicadores))
        {
            Assert.Equal(S(esperado, "rot"), obtido.Rotulo);
            Assert.Equal(S(esperado, "val"), obtido.Valor);
            Assert.Equal(S(esperado, "ctx"), obtido.Contexto);
            Assert.Equal(esperado.TryGetProperty("cor", out _), obtido.EmAlerta);
        }

        Assert.Equal(S(caso, "tituloA"), textos.TituloDoMensal);
        Assert.Equal(S(caso, "tituloB"), textos.TituloDoAcumulado);
        var mensal = caso.GetProperty("mensal").EnumerateArray().ToList();
        var meses = analise.Meses();
        Assert.Equal(mensal.Count, meses.Count);
        foreach (var (esperado, mes) in mensal.Zip(meses))
        {
            Assert.Equal(Textos(esperado).Where(t => !t.StartsWith("Clique", StringComparison.Ordinal)), Dica(textos.DetalheDoMes(mes)));
        }

        var acumulado = analise.Acumulado();
        foreach (var (esperado, i) in caso.GetProperty("acumulado").EnumerateArray().Select((e, i) => (e, i)))
        {
            Assert.Equal(Textos(esperado), Dica(textos.DetalheDoAcumulado(acumulado, i)));
        }

        ConferirMatriz(caso, analise);
        if (caso.TryGetProperty("ficha", out var ficha))
        {
            ConferirFicha(ficha, new(Modelo, estado.Beneficiario!, analise.Periodo));
        }
    }

    private static void ConferirMatriz(JsonElement caso, AnaliseDoFluxo analise)
    {
        var web = caso.GetProperty("retrato").GetProperty("matriz");
        var matriz = new MatrizDoFluxo(analise);
        var textos = new TextosDaMatriz(analise, matriz);
        Assert.Equal(S(caso, "unidade"), "· " + textos.Unidade);
        Assert.Equal(
            Textos(web.GetProperty("cabecalho")),
            [textos.TituloDaVisao, .. matriz.Colunas.Select(c => c.Rotulo), "Total", textos.TituloDoAnterior, "Var R$", "Var %", "% do bloco"]);

        var linhas = matriz.Linhas();
        var daWeb = web.GetProperty("linhas").EnumerateArray().ToList();
        var proprias = linhas.Where(l => l.Escondidos == 0).ToList();
        Assert.Equal(daWeb.Count, proprias.Count);
        foreach (var (esperada, linha) in daWeb.Zip(proprias))
        {
            Assert.Equal(Textos(esperada.GetProperty("celulas")), [linha.No.Rotulo, .. textos.Celulas(linha)]);
            Assert.Equal(esperada.GetProperty("nivel").GetInt32(), linha.No.Nivel);
        }

        var notas = linhas.Where(l => l.Escondidos > 0).Select(l => TextosDaMatriz.MaisBeneficiarios(l.Escondidos)).ToList();
        if (textos.NotaDosBeneficiarios.Length > 0)
        {
            notas.Add(textos.NotaDosBeneficiarios);
        }

        Assert.Equal(Textos(web.GetProperty("notas")), notas);
        var rodape = web.GetProperty("rodape").EnumerateArray().ToList();
        if (matriz.TemResultado)
        {
            var (periodo, acumulado) = textos.Resultado();
            Assert.Equal(Textos(rodape[0]), ["(=) RESULTADO DO PERÍODO", .. periodo]);
            Assert.Equal(Textos(rodape[1]), ["RESULTADO ACUMULADO", .. acumulado]);
        }
        else
        {
            Assert.Empty(rodape);
        }

        var gaveta = caso.GetProperty("gaveta");
        if (gaveta.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        var primeira = linhas[0].No;
        var lancamentos = LancamentoDoFluxo.De(Modelo, primeira, matriz.ColunaTotal);
        Assert.Equal(S(gaveta, "titulo"), TextosDaMatriz.TituloDosLancamentos(primeira, matriz.ColunaTotal, lancamentos));
        foreach (var (esperada, l) in gaveta.GetProperty("linhas").EnumerateArray().Zip(lancamentos))
        {
            Assert.Equal(
                Textos(esperada),
                [Formato.Data(l.Data), l.Nome, TextosDaMatriz.ValorDoLancamento(l), l.Tipo, l.Obra, l.Grupo, l.Numero, l.Erp, l.Historico]);
        }
    }

    private static void ConferirFicha(JsonElement web, FichaDoBeneficiario ficha)
    {
        Assert.Equal(S(web, "sub"), TextosDaFicha.Identificacao(ficha));
        foreach (var (esperado, q) in web.GetProperty("quadros").EnumerateArray().Zip(TextosDaFicha.Quadros(ficha)))
        {
            // A web escreve o "em aberto" como atalho para Contas a pagar.
            var textos = Textos(esperado).Select(t => t.Replace(" → Contas a pagar", string.Empty, StringComparison.Ordinal));
            Assert.Equal(textos, [q.Rotulo, q.Valor, q.Contexto]);
        }

        foreach (var (lista, partes) in new[] { ("obras", ficha.PorObra), ("tipos", ficha.PorTipo) })
        {
            Assert.Equal(
                web.GetProperty(lista).EnumerateArray().Select(l => (l[0].GetString(), l[2].GetString())),
                partes.Select(p => ((string?)p.Nome, (string?)Moeda.Compacto(p.Valor))));
        }
    }

    private static List<string> Dica(Detalhe detalhe) => [detalhe.Titulo, .. detalhe.Linhas.Select(l => l.Rotulo + l.Valor)];

    private static string S(JsonElement e, string nome) => e.GetProperty(nome).GetString()!;

    private static List<string> Textos(JsonElement lista) => [.. lista.EnumerateArray().Select(t => t.GetString()!)];

    /// <summary>Refaz, no estado do app, a sequência de toques que o gerador fez na web.</summary>
    private static EstadoDoFluxo Estado(JsonElement passos)
    {
        string[] meses = ["jan", "fev", "mar", "abr", "mai", "jun", "jul", "ago", "set", "out", "nov", "dez"];
        var estado = EstadoDoFluxo.Inicial(Modelo.Hoje);
        foreach (var passo in passos.EnumerateArray())
        {
            var oque = passo[0].GetString();
            var valor = passo.GetArrayLength() > 1 ? passo[1].GetString()! : string.Empty;
            estado = oque switch
            {
                "ano" => estado with
                {
                    Ano = valor == "todos" ? null : int.Parse(valor, CultureInfo.InvariantCulture),
                    Periodo = PeriodoEscolhido.AnoAteHoje,
                },
                "mes" => estado with { Periodo = new(TipoDePeriodo.Mes, Array.IndexOf(meses, valor) + 1) },
                "tri" => estado with { Periodo = new(TipoDePeriodo.Trimestre, valor[0] - '0') },
                "livre" => estado with { Periodo = new(TipoDePeriodo.Livre, De: Data(valor), Ate: Data(passo[2].GetString()!)) },
                "obra" => estado with { Obra = valor },
                "tipo" => estado with { Tipo = valor },
                "grupo" => estado with { Grupo = valor },
                "erp" => estado with { Erp = valor == "G90" ? ErpsDoFluxo.G90 : ErpsDoFluxo.Informakon },
                "ben" => estado with { Beneficiario = Modelo.Procurar(valor).First(k => Modelo.Nome(k) == valor) },
                "modo" => estado with
                {
                    Modo = valor == "Obra" ? ModoDaMatriz.Obra : ModoDaMatriz.Beneficiario,
                    Nivel = 1,
                },
                "niv" => estado with { Nivel = int.Parse(valor, CultureInfo.InvariantCulture) },
                "mesd" => estado with { MesDetalhado = new(estado.Ano!.Value, Array.IndexOf(meses, valor) + 1, 1) },
                "acum" => estado with { AcumuladoOperacional = true },
                "ant" => estado with { CompararAnoAnterior = true },
                _ => throw new InvalidOperationException("passo desconhecido: " + oque),
            };
        }

        return estado;
    }

    private static DateOnly Data(string texto) => DateOnly.ParseExact(texto, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DadosDoFluxo Ler(JsonElement d)
    {
        List<string> obras = Textos(d.GetProperty("obras")), grupos = Textos(d.GetProperty("grupos")), subs = Textos(d.GetProperty("subs"));
        static string T(JsonElement e) => e.GetString()!;
        return new(
            Data(S(d, "hoje")),
            [
                .. d.GetProperty("p").EnumerateArray().Select(x => new Saida(
                    Data(T(x[0])), x[1].GetDecimal(), T(x[2]), obras[x[3].GetInt32()], grupos[x[4].GetInt32()], subs[x[5].GetInt32()],
                    T(x[6]), T(x[7]), T(x[9]), T(x[10]))),
            ],
            [
                .. d.GetProperty("e").EnumerateArray().Select(x => new Entrada(
                    Data(T(x[0])), x[1].GetDecimal(), T(x[2]), T(x[3]), T(x[4]), T(x[5]), T(x[6]), T(x[7]))),
            ],
            d.GetProperty("f").EnumerateObject().ToDictionary(
                p => p.Name,
                p => new Beneficiario(
                    S(p.Value, "n"), Textos(p.Value.GetProperty("outros")), p.Value.GetProperty("ab").GetDecimal(),
                    p.Value.GetProperty("venc").GetDecimal())),
            Textos(d.GetProperty("centros_excluidos")));
    }
}
