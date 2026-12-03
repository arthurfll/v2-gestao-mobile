using Alicerce.Gestao.Domain.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Domain.Tests;

/// <summary>Os casos de frontend/testes/teste_tesouraria_receber.test.ts (30/11/2026).</summary>
public class TextoDoReceberTests
{
    private static ItemAReceber Item(string obra, string competencia, int bm, bool protocolada = false, string tipo = ItemAReceber.Medicao) =>
        new(obra, null, obra, bm, tipo, protocolada, DateOnly.ParseExact(competencia, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), 100, 90);

    [Theory]
    [InlineData("INDEPENDENCIA", "Independencia")]
    [InlineData("Sinalize Jaguaribe", "Sinalize Jaguaribe")]
    [InlineData("Pavimentação da Rodovia em Pentecoste", "Pavimentação da Rodovia em Pentecoste")]
    [InlineData("Areninha Ubajara (ALOÍSIO DE OLIVEIRA)", "Areninha Ubajara (Aloísio de Oliveira)")]
    [InlineData("Areninha Baixio (Três poderes)", "Areninha Baixio (Três Poderes)")]
    [InlineData("Quixeré - Água Fria", "Quixeré - Água Fria")]
    [InlineData("FUNCIONAL III", "Funcional III")]
    [InlineData("Areninha Tianguá (CEASA)", "Areninha Tianguá (CEASA)")]
    public void Nome_da_obra_com_a_primeira_letra_maiuscula(string cadastro, string esperado) =>
        Assert.Equal(esperado, TextoDoReceber.NomeDaObra(cadastro));

    [Fact]
    public void Competencia_da_mais_nova_para_a_mais_antiga_com_o_reajuste_junto_pela_data()
    {
        var ordenados = TextoDoReceber.Ordenar(
        [
            Item("Uiraponga", "2026-09-01", 2), Item("Quixadá", "2026-11-01", 3),
            Item("Acopiara", "2026-10-01", 1, tipo: ItemAReceber.Reajuste), Item("INDEPENDENCIA", "2026-11-01", 10),
        ]);

        Assert.Equal(["INDEPENDENCIA", "Quixadá", "Acopiara", "Uiraponga"], ordenados.Select(i => i.Obra));
    }

    [Fact]
    public void Mesma_obra_no_mesmo_mes_traz_o_BM_mais_alto_primeiro()
    {
        ItemAReceber[] originais = [Item("Acopiara", "2026-09-01", 1), Item("Acopiara", "2026-09-01", 2)];

        Assert.Equal([2, 1], TextoDoReceber.Ordenar(originais).Select(i => i.Bm!.Value));
        Assert.Equal([1, 2], originais.Select(i => i.Bm!.Value));
    }

    [Theory]
    [InlineData("009/2026", "009/2026")]
    [InlineData("875/2024 e 874/2024", "875/2024\n874/2024")]
    [InlineData(null, "—")]
    [InlineData("  ", "—")]
    public void Numero_oficial_um_dois_ou_nenhum(string? numero, string esperado) =>
        Assert.Equal(esperado, TextoDoReceber.NumeroDoContrato(numero));

    [Fact]
    public void Situacao_curta_inclusive_no_reajuste()
    {
        Assert.Equal("Protocolada", TextoDoReceber.Situacao(Item("A", "2026-09-01", 1, true)));
        Assert.Equal("Não protocolada", TextoDoReceber.Situacao(Item("A", "2026-09-01", 1)));
        Assert.Equal("Protocolada", TextoDoReceber.Situacao(Item("A", "2026-09-01", 1, true, ItemAReceber.Reajuste)));
    }
}
