using System.Globalization;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Estimativas pelo histórico do ERP (frontend/src/paginas/contaspagar/desenho.ts).</summary>
public static partial class EstimativaDeDivida
{
    private static readonly (Regex Padrao, string Nome)[] Bancos =
    [
        (Itau(), "Itaú"), (Bradesco(), "Bradesco"), (Santander(), "Santander"), (JohnDeere(), "John Deere"), (Bnb(), "BNB"),
        (Veneza(), "Veneza"), (Sotreq(), "Sotreq"), (Caixa(), "Caixa"), (BancoDoBrasil(), "Banco do Brasil"),
    ];

    /// <summary>Nome curto do credor.</summary>
    public static string Credor(string fornecedor) =>
        Bancos.FirstOrDefault(b => b.Padrao.IsMatch(fornecedor)).Nome ?? fornecedor;

    /// <summary>Taxa implícita ao mês: valor contratado = parcela × (1 − (1+i)^−n) / i.</summary>
    public static double? Taxa(double contratado, int parcelas, double parcela)
    {
        if (!(contratado > 0 && parcelas > 0 && parcela > 0) || parcela * parcelas <= contratado)
        {
            return null;
        }

        double F(double i) => (parcela * (1 - Math.Pow(1 + i, -parcelas)) / i) - contratado;
        double a = 1e-6, b = .1;
        if (F(b) > 0)
        {
            return null;
        }

        for (var k = 0; k < 80; k++)
        {
            var c = (a + b) / 2;
            if (F(c) > 0)
            {
                a = c;
            }
            else
            {
                b = c;
            }
        }

        return (a + b) / 2;
    }

    /// <summary>Monta o contrato a partir das parcelas em aberto (mesmo fornecedor e início de histórico).</summary>
    public static ContratoDeDivida Contrato(IReadOnlyList<Titulo> titulos, DateOnly hoje)
    {
        var primeiro = titulos[0];
        var parcelas = titulos.OrderBy(t => t.Vencimento).ToList();
        var valores = parcelas.Select(t => t.Valor).Order().ToList();
        var mediana = valores[valores.Count / 2];
        var contratado = Contratado(primeiro.Historico);
        var total = TotalDeParcelas(primeiro.Historico);
        var taxa = contratado is { } pv && total is { } quantas ? Taxa((double)pv, quantas, (double)mediana) : null;
        decimal? devedor = taxa is { } i
            ? (decimal)parcelas.Sum(t => (double)t.Valor / Math.Pow(1 + i, Math.Max(0, t.Vencimento.DayNumber - hoje.DayNumber) / 30.4))
            : null;
        return new(
            Credor(primeiro.Fornecedor), primeiro.Fornecedor, primeiro.Historico,
            primeiro.Grupo == GruposDeTitulo.Financiamentos, primeiro.GrupoNoErp, primeiro.Credito, parcelas,
            parcelas.Sum(t => t.Valor), parcelas.FirstOrDefault(t => t.Vencimento >= hoje) ?? parcelas[0],
            parcelas[^1].Vencimento, parcelas.Count(t => t.Vencimento < hoje), mediana, contratado, total,
            total is { } todas ? Math.Max(0, todas - parcelas.Count) : null, taxa, devedor,
            CapitalDeGiro().IsMatch(primeiro.Historico));
    }

    private static decimal? Contratado(string historico) =>
        ValorNoHistorico().Match(historico) is { Success: true } achado
        && decimal.TryParse(
            achado.Groups[1].Value.Replace(".", string.Empty).Replace(',', '.'),
            NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var valor)
            ? valor
            : null;

    private static int? TotalDeParcelas(string historico) =>
        ParcelasNoHistorico().Match(historico) is { Success: true } achado
        && int.TryParse(achado.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var quantas)
        && quantas > 0
            ? quantas
            : null;

    [GeneratedRegex(@"(?:R\$|\$)\s*([0-9.]+,[0-9]{2})")]
    private static partial Regex ValorNoHistorico();

    [GeneratedRegex(@"EM\s+([0-9]+)\s*X?\s*PARC", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ParcelasNoHistorico();

    [GeneratedRegex("GIRO|FGI|FAMPE", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CapitalDeGiro();

    [GeneratedRegex("ITAU|ITAÚ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Itau();

    [GeneratedRegex("BRADESCO", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Bradesco();

    [GeneratedRegex("SANTANDER", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Santander();

    [GeneratedRegex("JOHN DEERE", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex JohnDeere();

    [GeneratedRegex("BNB|NORDESTE", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Bnb();

    [GeneratedRegex("VENEZA", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Veneza();

    [GeneratedRegex("SOTREQ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Sotreq();

    [GeneratedRegex("CAIXA|CEF", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Caixa();

    [GeneratedRegex("B DO BRASIL|BANCO DO BRASIL|^BB", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex BancoDoBrasil();
}
