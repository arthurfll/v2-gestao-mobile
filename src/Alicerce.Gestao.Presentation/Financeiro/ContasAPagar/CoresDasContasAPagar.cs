using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Nomes dos tokens de Resources/Styles/ContasAPagar.xaml.</summary>
public static class CoresDasContasAPagar
{
    public const string Emprestimo = "CapEmprestimo";
    public const string Financiamento = "CapFinanciamento";
    public const string Limite = "CapLimite";
    public const string EmprestimoAPagar = "CapEmprestimoAPagar";
    public const string FinanciamentoAPagar = "CapFinanciamentoAPagar";
    public const string Deve = "CapCritico";
    public const string AReceber = "CapAReceber";

    private static readonly string[] DasPrioridades =
        ["CapNaoAdiavel", "CapAtraso", "CapCritico", "CapConferir", "CapNegociavel"];

    public static string DaPrioridade(int posicao) => DasPrioridades[posicao];

    public static IReadOnlyList<Legenda> LegendasDePrioridade { get; } =
        [.. Prioridades.Todas.Select((p, i) => new Legenda(p.Nome, DasPrioridades[i]))];

    /// <summary>Barra proporcional ao maior valor da lista: o que falta fica transparente.</summary>
    public static IReadOnlyList<Segmento> Barra(decimal maximo, params IEnumerable<Segmento> partes)
    {
        var lista = partes.Where(p => p.Valor > 0).ToList();
        lista.Add(new(maximo - lista.Sum(p => p.Valor), string.Empty));
        return lista;
    }
}
