using System.Globalization;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Datas como a API as escreve. Formato diferente é erro, nunca um palpite.</summary>
internal static class DataDaApi
{
    private static CultureInfo Invariante => CultureInfo.InvariantCulture;

    /// <summary><c>yyyy-MM-dd</c>; se vier com hora, vale a data (como o <c>slice(0, 10)</c> da web).</summary>
    public static DateOnly Dia(string texto) => DateOnly.ParseExact(
        texto.Length > 10 && texto[10] == 'T' ? texto[..10] : texto, "yyyy-MM-dd", Invariante);

    public static DateOnly? DiaOpcional(string? texto) => string.IsNullOrEmpty(texto) ? null : Dia(texto);

    /// <summary><c>yyyy-MM</c> vira o primeiro dia do mês.</summary>
    public static DateOnly Mes(string texto) => DateOnly.ParseExact(texto, "yyyy-MM", Invariante);

    public static DateOnly? MesOpcional(string? texto) => string.IsNullOrEmpty(texto) ? null : Mes(texto);

    /// <summary>Instante com fuso: <c>Z</c> (UTC) ou deslocamento.</summary>
    public static DateTimeOffset Instante(string texto) =>
        DateTimeOffset.Parse(texto, Invariante, DateTimeStyles.AssumeUniversal);

    /// <summary><c>yyyy-MM-ddTHH:mm</c> sem fuso: já é o horário de Fortaleza.</summary>
    public static DateTime HoraLocal(string texto) =>
        DateTime.ParseExact(texto, "yyyy-MM-dd'T'HH:mm", Invariante);

    public static DateTimeOffset? InstanteOpcional(string? texto) => string.IsNullOrEmpty(texto) ? null : Instante(texto);

    public static string Escrever(DateOnly dia) => dia.ToString("yyyy-MM-dd", Invariante);

    public static string EscreverMes(DateOnly mes) => mes.ToString("yyyy-MM", Invariante);
}
