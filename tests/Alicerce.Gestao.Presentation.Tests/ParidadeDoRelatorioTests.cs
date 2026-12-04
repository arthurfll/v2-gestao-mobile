using System.Text.Json;
using Alicerce.Gestao.Domain.Contratos.Relatorio;
using Alicerce.Gestao.Infrastructure.Contratos.Relatorio;
using Alicerce.Gestao.Presentation.Contratos.Relatorio;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// O Relatório de medições, comparado com o que o <c>desenho.ts</c> original escreve sobre respostas sintéticas
/// (tests/Paridade/gerar-relatorio.mjs), passando pelo mapeamento de produção.
/// </summary>
public class ParidadeDoRelatorioTests
{
    private static readonly JsonElement Arquivo =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "relatorio.json"))).RootElement;

    public static TheoryData<int> Casos => [.. Enumerable.Range(0, Arquivo.GetArrayLength())];

    private static string T(JsonElement e, string nome) => e.GetProperty(nome).GetString()!;

    private static List<string> Textos(JsonElement e, string nome) =>
        [.. e.GetProperty(nome).EnumerateArray().Select(v => v.GetString()!)];

    private static (RelatorioDeMedicoes Relatorio, JsonElement Web) Caso(int i)
    {
        var caso = Arquivo[i];
        var dto = caso.GetProperty("resposta").Deserialize(JsonDoRelatorio.Default.RelatorioDto)!;
        return (RelatorioDeMedicoesApi.Mapear(dto), caso.GetProperty("web"));
    }

    [Theory]
    [MemberData(nameof(Casos))]
    public void Cabecalho_lista_e_consulta(int i)
    {
        var (r, web) = Caso(i);

        Assert.Equal<string>(Textos(web, "chips"), TextosDoRelatorio.Chips(r.Filtros, r.Opcoes).ToList());
        Assert.Equal(T(web, "titulo"), TextosDoRelatorio.TituloDaLista(r.Filtros.Indicador));
        Assert.Equal((T(web, "destaque"), T(web, "contexto")), TextosDoRelatorio.Destaque(r));
        Assert.Equal<string>(
            Textos(web, "cartoes"),
            Enum.GetValues<IndicadorDoRelatorio>().Select(k => Domain.Comum.Formato.Reais(r.Totais.De(k))).ToList());
        Assert.Contains("Retenção " + T(web, "retencao") + "\n", TextosDoRelatorio.Rodape(r.Lista));
        Assert.Equal(T(web, "extraido"), TextosDoRelatorio.DataHora(r.ExtraidoEm));
        Assert.Equal(T(web, "consulta"), RelatorioDeMedicoesApi.Caminho(r.Filtros));
    }

    [Theory]
    [MemberData(nameof(Casos))]
    public void Linhas(int i)
    {
        var (r, web) = Caso(i);

        foreach (var (esperado, linha) in web.GetProperty("linhas").EnumerateArray().Zip(r.Grupos[0].Linhas))
        {
            Assert.Equal((T(esperado, "status"), T(esperado, "detalhe")), TextosDoRelatorio.Status(linha));
            Assert.Equal(T(esperado, "idade"), TextosDoRelatorio.Idade(linha));
            Assert.Equal(T(esperado, "classe"), linha.Parado ? "crit" : linha.Alerta ? "amb" : "neutra");
            Assert.Equal(T(esperado, "retencao"), TextosDoRelatorio.Retencao(linha.Retencao));
            Assert.Equal(T(esperado, "competencia"), TextosDoRelatorio.Mes(linha.Competencia));
        }
    }
}
