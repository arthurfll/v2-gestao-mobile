namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Valores inventados que se repetem a cada execução.</summary>
internal sealed class Sorteio(int semente)
{
    private long _estado = semente;

    public decimal Entre(decimal minimo, decimal maximo)
    {
        _estado = _estado * 48271 % 2147483647;
        return Math.Round(minimo + (_estado / 2147483647m * (maximo - minimo)), 2);
    }
}
