using System.Globalization;

namespace Alicerce.Gestao.Domain.Lancamentos.Cadastros;

/// <summary>Leitura dos campos que na web têm tipo próprio no navegador (data e número inteiro).</summary>
public static class CamposDigitados
{
    private static readonly string[] FormatosDeData = ["d'/'M'/'yyyy", "ddMMyyyy", "yyyy-MM-dd"];

    /// <summary>Em branco devolve verdadeiro com data nula.</summary>
    public static bool Data(string? texto, out DateOnly? data)
    {
        data = null;
        if (string.IsNullOrWhiteSpace(texto))
        {
            return true;
        }

        if (!DateOnly.TryParseExact(texto.Trim(), FormatosDeData, CultureInfo.InvariantCulture, DateTimeStyles.None, out var lida)
            || lida.Year < 1900)
        {
            return false;
        }

        data = lida;
        return true;
    }

    /// <summary>Inteiro sem sinal. Em branco devolve verdadeiro com número nulo.</summary>
    public static bool Inteiro(string? texto, out int? numero)
    {
        numero = null;
        if (string.IsNullOrWhiteSpace(texto))
        {
            return true;
        }

        if (!int.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var lido))
        {
            return false;
        }

        numero = lido;
        return true;
    }
}
