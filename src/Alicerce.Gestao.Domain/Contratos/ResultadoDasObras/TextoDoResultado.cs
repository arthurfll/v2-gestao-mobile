using System.Globalization;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Formatos próprios do Resultado (<c>MI</c>, <c>PCT</c> e <c>MG</c>, resultado/desenho.ts).</summary>
public static class TextoDoResultado
{
    public const string AConferir = "a conferir";

    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    public static string Mi(decimal valor) => Moeda.Compacto(valor, 1);

    public static string Pct(decimal? razao)
    {
        if (razao is not { } x)
        {
            return "—";
        }

        var inteiro = Math.Round(x * 100, 0, MidpointRounding.AwayFromZero);

        // Como no navegador: uma perda menor que meio por cento continua com o sinal.
        return (inteiro == 0 && x < 0 ? "-0" : inteiro.ToString("#,##0", Cultura)) + "%";
    }

    /// <summary>Percentual bloqueado pela conciliação vira "a conferir"; o dinheiro nunca é escondido.</summary>
    public static string Pct(decimal? razao, bool bloqueado) => bloqueado ? AConferir : Pct(razao);

    /// <summary>
    /// Quando a margem passa de 100%, mostra o custo em dinheiro como múltiplo da receita (receita = resultado + custo):
    /// a base percentual pode excluir reajustes, e deduzir o custo dela inventaria um número.
    /// </summary>
    public static string Margem(decimal resultado, decimal custo, decimal baseDoPercentual, string receitaTexto, string custoTexto)
    {
        if (baseDoPercentual <= 0)
        {
            return "—";
        }

        if (Math.Abs(resultado / baseDoPercentual) <= 1)
        {
            return Pct(resultado / baseDoPercentual);
        }

        var receita = resultado + custo;
        var vezes = receita > 0 ? custo / receita : 0;
        return $"{custoTexto} = {Math.Round(vezes, 1, MidpointRounding.AwayFromZero).ToString("#,##0.#", Cultura)}× o {receitaTexto}";
    }
}
