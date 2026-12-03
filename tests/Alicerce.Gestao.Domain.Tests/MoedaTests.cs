using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Tests;

/// <summary>Mesma saída de <c>comp</c> na web.</summary>
public class MoedaTests
{
    [Theory]
    [InlineData(-2_600_000, 1, "−R$ 2,6 mi")]
    [InlineData(23_500_000, 1, "R$ 23,5 mi")]
    [InlineData(1_000_000, 2, "R$ 1 mi")]
    [InlineData(1_150_000, 2, "R$ 1,15 mi")]
    [InlineData(420_500, 1, "R$ 421 mil")]
    [InlineData(999, 1, "R$ 999")]
    [InlineData(0, 1, "R$ 0")]
    public void Compacto(int valor, int casas, string esperado) => Assert.Equal(esperado, Moeda.Compacto(valor, casas));
}
