using System.Text.Json;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Inicio;
using Alicerce.Gestao.Infrastructure.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Os números das portas, comparados com o <c>resumoTesouraria</c> e o <c>modelo</c> originais da web sobre dados
/// sintéticos (tests/Paridade/gerar-inicio.mjs), passando pelo mapeamento de produção.
/// </summary>
public class ParidadeDoInicioTests
{
    private static JsonElement Ler(string arquivo) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", arquivo))).RootElement;

    [Theory]
    [InlineData("aperto")]
    [InlineData("folga")]
    public void Porta_financeiro(string nomeDaBase)
    {
        var dados = TesourariaApi.Mapear(Ler("tesouraria.json").GetProperty("bases").GetProperty(nomeDaBase)
            .Deserialize(JsonDaTesouraria.Default.TesourariaDto)!);
        var web = Ler("inicio.json").GetProperty("tesouraria").GetProperty(nomeDaBase);

        var resumo = ResumoFinanceiro.De(dados);

        Assert.Equal(web.GetProperty("posicao").GetString(), Moeda.Compacto(resumo.PosicaoBancaria!.Value, 1));
        Assert.Equal(web.GetProperty("situacao").GetString(), resumo.Situacao);
        Assert.Equal(dados.Realizado.Count, resumo.Meses.Count);
    }

    [Fact]
    public void Porta_contratos()
    {
        var inicio = Ler("inicio.json");
        var dados = PainelDeContratosApi.Mapear(
            inicio.GetProperty("contratos").Deserialize(JsonDoPainelDeContratos.Default.PainelDeContratosDto)!);
        var web = inicio.GetProperty("porta");

        var resumo = ResumoContratos.De(new ModeloDeContratos(dados));

        Assert.Equal(web.GetProperty("aReceber").GetString(), Moeda.Compacto(resumo.AReceber, 1));
        Assert.Equal(web.GetProperty("alerta").GetString(), resumo.Alerta);
        // A web soma em ponto flutuante.
        Assert.Equal(
            web.GetProperty("etapas").EnumerateArray().Select(v => Math.Round(v.GetDecimal(), 2)),
            resumo.Etapas.Select(e => Math.Round(e.Valor, 2)));
    }
}
