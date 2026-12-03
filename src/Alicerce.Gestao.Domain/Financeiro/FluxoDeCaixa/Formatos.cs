using System.Globalization;

namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Datas curtas dos rótulos (<c>dBR</c>).</summary>
public static class Formatos
{
    public static string Dia(DateOnly data) => data.ToString("dd'/'MM", CultureInfo.InvariantCulture);

    public static string DiaComAno(DateOnly data) => data.ToString("dd'/'MM'/'yy", CultureInfo.InvariantCulture);
}
