using System.Globalization;
using System.Text.Json;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Infrastructure.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Mesma entrada, mesma saída de frontend/src/paginas/folha/desenho.ts. O arquivo é gerado por
/// tests/Paridade/gerar-folha.mjs, que roda o desenho original sobre dados sintéticos.
/// </summary>
public class ParidadeDaFolhaTests
{
    private static readonly JsonDocument Paridade =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "folha.json")));

    public static TheoryData<int> Casos() =>
        [.. Enumerable.Range(0, Paridade.RootElement.GetProperty("casos").GetArrayLength())];

    [Theory]
    [MemberData(nameof(Casos))]
    public void Mesmos_numeros_e_textos_da_web(int indice)
    {
        var caso = Paridade.RootElement.GetProperty("casos")[indice];
        var dados = Ler(Paridade.RootElement.GetProperty("dados"));
        if (caso.TryGetProperty("semVencido", out _))
        {
            dados = dados with { APagar = [.. dados.APagar.Take(2)] };
        }

        var f = caso.GetProperty("filtro");
        string? Campo(string nome) => f.TryGetProperty(nome, out var v) ? v.GetString() : null;
        var modelo = new ModeloDaFolha(dados);
        var analise = new AnaliseDaFolha(modelo, new(
            Campo("ano") is { } a ? int.Parse(a, CultureInfo.InvariantCulture) : null, Campo("tipo"), Campo("local"), Campo("obra")));
        var textos = new TextosDaFolha(modelo, analise);
        var web = caso.GetProperty("retrato");

        Assert.Equal(web.GetProperty("periodo").GetString(), textos.Periodo);
        Assert.Equal(web.GetProperty("nome").GetString(), textos.Selecao);
        Assert.Equal(web.GetProperty("manchete").GetString(), textos.Manchete);

        var cartoes = web.GetProperty("cartoes").EnumerateArray().ToList();
        var indicadores = textos.Indicadores();
        for (var i = 0; i < cartoes.Count; i++)
        {
            Assert.Equal(cartoes[i].GetProperty("rot").GetString(), indicadores[i].Rotulo);
            Assert.Equal(cartoes[i].GetProperty("val").GetString(), indicadores[i].Valor);
            Assert.Equal(cartoes[i].GetProperty("ctx").GetString(), indicadores[i].Contexto);
            var cor = cartoes[i].TryGetProperty("cor", out var c) ? c.GetString() : null;
            Assert.Equal(cor == "critico", indicadores[i].EmAlerta);
            Assert.Equal(cor == "aviso", indicadores[i].EmAviso);
        }

        var grafico = analise.GraficoPrincipal();
        var meses = web.GetProperty("meses").EnumerateArray().ToList();
        Assert.Equal(meses.Count, grafico.Count);
        foreach (var (esperado, obtido) in meses.Zip(grafico))
        {
            Iguais(esperado.GetProperty("valores"), obtido.Camadas);
            Igual(esperado.GetProperty("anterior"), obtido.AnoAnterior);
            Igual(esperado.GetProperty("razao"), obtido.SobreMedido);
        }

        var obras = analise.OndeEstaAFolha();
        var obrasDaWeb = web.GetProperty("obras").EnumerateArray()
            .Where(o => analise.Filtro.Obra is null || o.GetProperty("nome").GetString() == analise.Filtro.Obra).ToList();
        foreach (var esperada in obrasDaWeb)
        {
            var obtida = Assert.Single(obras, o => o.Nome == esperada.GetProperty("nome").GetString());
            Igual(esperada.GetProperty("media"), obtida.MediaMensal);
            Igual(esperada.GetProperty("total"), obtida.Total);
            Igual(esperada.GetProperty("medido"), obtida.Medido);
        }

        // Os selos de "onde está a folha", na ordem da tela.
        var selos = caso.GetProperty("selos").EnumerateArray().ToList();
        foreach (var (selo, obra) in selos.Zip(obras))
        {
            Assert.Equal(selo.GetProperty("alto").GetBoolean(), obra.Pesada);
        }

        var estrutura = analise.GraficoDaEstrutura();
        foreach (var (esperado, obtido) in web.GetProperty("estrutura").EnumerateArray().Zip(estrutura))
        {
            Igual(esperado.GetProperty("escritorio"), obtido.Escritorio);
            Igual(esperado.GetProperty("unico"), obtido.GastoUnico);
            Igual(esperado.GetProperty("equipamentos"), obtido.Equipamentos);
            Igual(esperado.GetProperty("medido"), obtido.Medido);
        }

        foreach (var (esperado, obtido) in web.GetProperty("cem").EnumerateArray().Zip(analise.DeCadaCem()))
        {
            Igual(esperado.GetProperty("valor"), obtido.SobreMedido);
        }
    }

    private static void Iguais(JsonElement esperados, IReadOnlyList<decimal> obtidos)
    {
        Assert.Equal(esperados.GetArrayLength(), obtidos.Count);
        foreach (var (e, o) in esperados.EnumerateArray().Zip(obtidos))
        {
            Igual(e, o);
        }
    }

    // A web soma em ponto flutuante: a folga cobre só o erro de representação.
    private static void Igual(JsonElement esperado, decimal? obtido)
    {
        if (esperado.ValueKind == JsonValueKind.Null)
        {
            Assert.Null(obtido);
            return;
        }

        Assert.NotNull(obtido);
        var e = esperado.GetDouble();
        Assert.InRange((double)obtido.Value, e - (Math.Abs(e) * 1e-9) - 1e-9, e + (Math.Abs(e) * 1e-9) + 1e-9);
    }

    // O mapeamento é o de produção: o mesmo que lê a API.
    private static DadosDaFolha Ler(JsonElement d) =>
        FolhaApi.Mapear(d.Deserialize(JsonDaFolha.Default.FolhaDto)!);
}
