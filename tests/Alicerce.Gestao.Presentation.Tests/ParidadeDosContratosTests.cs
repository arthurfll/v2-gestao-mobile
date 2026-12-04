using System.Text.Json;
using Alicerce.Gestao.Domain.Contratos.Carteira;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.PorObra;
using Alicerce.Gestao.Infrastructure.Contratos.Painel;
using Alicerce.Gestao.Presentation.Contratos.Carteira;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using Alicerce.Gestao.Presentation.Contratos.PorObra;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Carteira e Por obra, comparadas com o que o <c>montarCarteira</c> e o <c>montarPorObra</c> originais da web
/// escrevem sobre dados sintéticos (tests/Paridade/gerar-contratos.mjs), passando pelo mapeamento de produção.
/// </summary>
public class ParidadeDosContratosTests
{
    private static readonly JsonElement Arquivo =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "contratos.json"))).RootElement;

    private static ModeloDeContratos Modelo() => new(PainelDeContratosApi.Mapear(
        Arquivo.GetProperty("dados").Deserialize(JsonDoPainelDeContratos.Default.PainelDeContratosDto)!));

    private static string T(JsonElement e, string nome) => e.GetProperty(nome).GetString()!;

    private static string[] Textos(JsonElement e, string nome) =>
        [.. e.GetProperty(nome).EnumerateArray().Select(v => v.GetString()!)];

    private static void Cartoes(JsonElement web, IReadOnlyList<IndicadorDeContratos> indicadores)
    {
        var esperados = web.GetProperty("cartoes").EnumerateArray().ToList();
        Assert.Equal(esperados.Count, indicadores.Count);
        foreach (var (esperado, indicador) in esperados.Zip(indicadores))
        {
            Assert.Equal(T(esperado, "rot"), indicador.Rotulo);
            Assert.Equal(T(esperado, "val"), indicador.Valor);
            if (indicador.TemLegendas)
            {
                Assert.Equal(Textos(esperado, "legendas"), indicador.Legendas.Select(l => l.Rotulo));
            }
            else
            {
                Assert.Equal(T(esperado, "ctx"), indicador.Cartao.Contexto);
            }
        }
    }

    [Theory]
    [InlineData(SituacaoDaCarteira.Ativos, "Ativos")]
    [InlineData(SituacaoDaCarteira.Finalizados, "Finalizados")]
    [InlineData(SituacaoDaCarteira.Todos, "Todos")]
    public void Carteira(SituacaoDaCarteira situacao, string chave)
    {
        var web = Arquivo.GetProperty("carteira").GetProperty(chave);
        var analise = new AnaliseDaCarteira(Modelo(), situacao);
        var textos = new TextosDaCarteira(analise);

        Assert.Equal(T(web, "manchete"), textos.Manchete);
        Cartoes(web, textos.Indicadores());
        Assert.Equal(
            Textos(web, "titulos").Skip(1),
            new List<string> { textos.TituloDaCarteira, textos.TituloDosReajustes, textos.TituloDasProtocoladas });

        var contratos = analise.Ordenados.Select(k => textos.Contrato(k, _ => null)).ToList();
        var linhas = web.GetProperty("contratos").EnumerateArray().ToList();
        Assert.Equal(linhas.Select(l => T(l, "nome")), contratos.Select(c => c.Titulo));
        foreach (var (linha, item) in linhas.Zip(contratos))
        {
            var percentual = T(linha, "pct");
            Assert.Equal(T(linha, "sub"), item.Subtitulo);
            Assert.Equal(percentual.Length == 0 ? string.Empty : "medido " + percentual, item.Complemento);
            Assert.Equal<string>(Textos(linha, "valores"), new List<string> { item.Valor, item.NotaDoValor.Replace("a medir ", string.Empty) });
            Assert.Equal(Textos(linha, "tags"), item.Etiquetas.Select(e => e.Texto));
        }

        var concluidos = analise.ConcluidosNaLista.Select(k => textos.Concluido(k, _ => null)).ToList();
        var web2 = web.GetProperty("concluidos").EnumerateArray().ToList();
        Assert.Equal(web2.Select(l => (T(l, "nome"), T(l, "valor"))), concluidos.Select(c => (c.Titulo, c.Valor)));
        Assert.Equal(web2.SelectMany(l => Textos(l, "tags")), concluidos.SelectMany(c => c.Etiquetas).Select(e => e.Texto));

        var reajustes = analise.Reajustes().Select(g => textos.Reajuste(g, _ => null)).ToList();
        Assert.Equal(
            web.GetProperty("reajustes").EnumerateArray()
                .Select(l => (T(l, "nome"), T(l, "sub"), $"{T(l, "onde")} · {T(l, "quando")}", T(l, "valor"))),
            reajustes.Select(r => (r.Titulo, r.Subtitulo, r.Complemento, r.Valor)));

        Assert.Equal(
            web.GetProperty("unidades").EnumerateArray()
                .Select(l => (T(l, "nome"), T(l, "qtd").Replace(" · ", string.Empty), T(l, "valor"))),
            textos.PorUnidade().Select(u => (u.Titulo, u.Subtitulo.Split(' ')[0], u.Valor)));
    }

    [Fact]
    public void Mapa_conta_os_mesmos_municipios()
    {
        var analise = new AnaliseDaCarteira(Modelo(), SituacaoDaCarteira.Ativos);

        Assert.Equal(Textos(Arquivo.GetProperty("carteira").GetProperty("Ativos"), "titulos")[0], new TextosDaCarteira(analise).TituloDoMapa);
    }

    public static TheoryData<int> Selecoes() =>
        [.. Enumerable.Range(0, Arquivo.GetProperty("porobra").GetArrayLength())];

    [Theory]
    [MemberData(nameof(Selecoes))]
    public void Por_obra(int indice)
    {
        var web = Arquivo.GetProperty("porobra")[indice];
        var modelo = Modelo();
        var analise = new AnaliseDaObra(modelo, web.GetProperty("contrato").GetInt32(), web.GetProperty("obra").GetInt32());
        var textos = new TextosDaObra(analise);

        Assert.Equal(T(web, "manchete"), textos.Manchete);
        Cartoes(web, textos.Indicadores());
        Assert.Equal<string>(Textos(web, "titulos"), new List<string> { textos.TituloDasMedicoes, textos.TituloDoLado, textos.TituloDoAcumulado });
        Assert.Equal<string>(Textos(web, "cadastro"), new List<string> { textos.Identificacao, textos.Erp });
        Assert.Equal(web.GetProperty("aviso").GetString(), textos.Aviso);

        Assert.Equal(
            web.GetProperty("etapas").EnumerateArray().Select(l => (T(l, "nome"), T(l, "valor"), T(l, "qtd"))),
            textos.Etapas().Select(e => (e.Titulo, e.Valor, e.NotaDoValor)));
        Assert.Equal(
            web.GetProperty("pendencias").EnumerateArray().Select(l => (T(l, "titulo"), T(l, "valor"), T(l, "sub"))),
            textos.Pendencias().Take(8).Select(p => (p.Titulo, p.Valor, p.Subtitulo)));
        Assert.Equal(
            web.GetProperty("recebimentos").EnumerateArray().Select(l => (T(l, "texto"), T(l, "fonte"), T(l, "valor"))),
            textos.Recebimentos().Take(4).Select(r => (r.Titulo, r.Subtitulo, r.Valor)));
        // O contrato aberto entra na lista mesmo sem medição, como na web.
        var lista = AnaliseDaObra.ContratosComMedicao(modelo);
        Assert.Equal(Textos(web, "opcoes").Length, lista.Count + (lista.Contains(analise.Contrato) ? 0 : 1));
    }
}
