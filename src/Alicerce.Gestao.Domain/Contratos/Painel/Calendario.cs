namespace Alicerce.Gestao.Domain.Contratos.Painel;

public static class Calendario
{
    /// <summary>
    /// <c>setMonth(getMonth() + 1)</c> do navegador: o dia que não existe no mês seguinte transborda (fimMes,
    /// frontend/src/paginas/contratos/modelo.ts).
    /// </summary>
    public static DateOnly UmMesDepois(DateOnly data) => new DateOnly(data.Year, data.Month, 1).AddMonths(1).AddDays(data.Day - 1);
}
