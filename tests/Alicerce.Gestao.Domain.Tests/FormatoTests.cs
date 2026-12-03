using System.Globalization;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Tests;

public class FormatoTests
{
    // Casos de frontend/testes/teste_estoque_prefixo_moeda.test.ts e do comentário de lerNumero.
    [Theory]
    [InlineData("R$ 2.500.000,00", "2500000")]
    [InlineData("1.234,56", "1234.56")]
    [InlineData("1234,56", "1234.56")]
    [InlineData("1234.56", "1234.56")]
    [InlineData("-358.000", "-358000")]
    [InlineData("358.000", "358000")]
    [InlineData("R$ 10", "10")]
    [InlineData("0", "0")]
    [InlineData("", "0")]
    [InlineData("   ", "0")]
    public void Le_numeros_como_a_web(string texto, string esperado) =>
        Assert.Equal(decimal.Parse(esperado, CultureInfo.InvariantCulture), LeitorDeNumero.Ler(texto));

    [Theory]
    [InlineData("abc")]
    [InlineData("1,2,3")]
    [InlineData("--5")]
    [InlineData("R$ x")]
    public void Texto_que_nao_e_numero_nao_vira_zero(string texto) => Assert.Null(LeitorDeNumero.Ler(texto));

    [Fact]
    public void Formata_reais_com_o_sinal_antes_do_simbolo()
    {
        Assert.Equal("-R$ 1.234,50", Formato.Reais(-1234.5m));
        Assert.Equal("R$ 0,00", Formato.Reais(0m));
        Assert.Equal("2.500.000,00", Formato.Numero(2_500_000m));
        Assert.Equal("0,13", Formato.Numero(0.125m));
    }

    [Fact]
    public void Data_e_hora_seguem_Fortaleza()
    {
        var instante = new DateTimeOffset(2026, 12, 4, 1, 30, 0, TimeSpan.Zero);

        Assert.Equal("03/12, 22:30", Formato.DataHora(instante));
        Assert.Equal("04/12/2026", Formato.Data(new DateOnly(2026, 12, 4)));
    }
}
