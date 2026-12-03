namespace Alicerce.Gestao.Domain.Comum;

/// <summary>"Hoje" segue America/Fortaleza (backend/app/tempo.py), seja qual for o fuso do aparelho.</summary>
public static class FusoDaEmpresa
{
    private static readonly TimeZoneInfo Zona = TimeZoneInfo.FindSystemTimeZoneById("America/Fortaleza");

    public static DateTimeOffset Converter(DateTimeOffset instante) => TimeZoneInfo.ConvertTime(instante, Zona);

    public static DateOnly Hoje(TimeProvider relogio) => DateOnly.FromDateTime(Converter(relogio.GetUtcNow()).DateTime);
}
