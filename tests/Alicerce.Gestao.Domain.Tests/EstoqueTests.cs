using Alicerce.Gestao.Domain.Lancamentos.Estoques;

namespace Alicerce.Gestao.Domain.Tests;

/// <summary>Casos de frontend/testes/teste_estoque_prefixo_moeda.test.ts.</summary>
public class EstoqueTests
{
    [Fact]
    public void Em_branco_nao_e_zero()
    {
        Assert.True(ValorDigitado.De("   ").EmBranco);
        Assert.Equal(0m, ValorDigitado.De("0").Numero);
        Assert.False(ValorDigitado.De("0").EmBranco);
        Assert.Equal(1234.56m, ValorDigitado.De("R$ 1.234,56").Numero);
    }

    [Theory]
    [InlineData("1234.56", "1.234,56")]
    [InlineData("1234,56", "1.234,56")]
    [InlineData("R$ 1.234,56", "1.234,56")]
    [InlineData("", "")]
    [InlineData("abc", "abc")]
    public void So_o_numero_valido_e_reformatado_ao_sair(string digitado, string esperado) =>
        Assert.Equal(esperado, ValorDigitado.AoSairDoCampo(digitado));

    [Theory]
    [InlineData("-1")]
    [InlineData("abc")]
    public void Negativo_e_texto_sao_invalidos(string texto) => Assert.True(ValorDigitado.De(texto).Invalido);
}
