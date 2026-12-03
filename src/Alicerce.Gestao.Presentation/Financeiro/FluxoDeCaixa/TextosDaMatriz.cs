using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Cabeçalho, células, lançamentos e ficha, escritos como na web.</summary>
public sealed class TextosDaMatriz(AnaliseDoFluxo analise, MatrizDoFluxo matriz)
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>Em R$ mil; por semana, em reais.</summary>
    public string Valor(decimal valor)
    {
        var numero = matriz.Mes is null ? valor / 1000 : valor;
        var arredondado = Math.Floor(numero + 0.5m);
        // Math.round do navegador escreve "-0" para o que arredonda a zero por baixo.
        return arredondado == 0 && numero < 0 ? "-0" : arredondado.ToString("#,##0", Cultura);
    }

    public string Unidade => matriz.Mes is { } mes ? $"{Texto.Mes(mes)} por semana · em R$" : "valores em R$ mil · data de pagamento";

    public string TituloDaVisao => analise.Estado.Modo switch
    {
        ModoDaMatriz.Obra => "Obra",
        ModoDaMatriz.Beneficiario => "Beneficiário",
        _ => "Natureza",
    };

    public string TituloDoAnterior => matriz.Anterior is { } a ? $"{a.De.Year} mesmo período" : "ano anterior";

    /// <summary>A linha na ordem das colunas da web: meses, total, ano anterior, var. R$, var. % e % do bloco.</summary>
    public IReadOnlyList<string> Celulas(LinhaDaMatriz linha)
    {
        var no = linha.No;
        var total = no.Valor(matriz.Periodo);
        return
        [
            .. matriz.Colunas.Select(c => no.Valor(c) is var v && v != 0 ? Valor(v) : string.Empty),
            Valor(total), Anterior(no), Diferenca(no), Variacao(no), DoBloco(linha),
        ];
    }

    public string Anterior(NoDaMatriz no) => matriz.Anterior is { } a ? Valor(no.Valor(a)) : "—";

    public string Diferenca(NoDaMatriz no) => matriz.Anterior is { } a ? Valor(no.Valor(matriz.Periodo) - no.Valor(a)) : "—";

    public string Variacao(NoDaMatriz no)
    {
        if (matriz.Anterior is not { } a)
        {
            return "—";
        }

        var antes = no.Valor(a);
        var atual = no.Valor(matriz.Periodo);
        return antes == 0 ? atual != 0 ? "nova" : string.Empty : TextosDoFluxo.Sinal((atual / antes) - 1);
    }

    /// <summary>Variação que a web pinta: entrada que caiu ou gasto que subiu.</summary>
    public bool VariacaoRuim(NoDaMatriz no)
    {
        if (matriz.Anterior is not { } a || no.Calculada || no.Valor(a) is var antes && antes == 0)
        {
            return false;
        }

        var x = (no.Valor(matriz.Periodo) / antes) - 1;
        return no.Tipo switch { TipoDeNo.Entradas => x < -0.1m, TipoDeNo.Saidas => x > 0.1m, _ => false };
    }

    public string DoBloco(LinhaDaMatriz linha) =>
        linha.No.Nivel == 1 || linha.DoBloco is null or 0
            ? string.Empty
            : Texto.Porcento(linha.No.Valor(matriz.Periodo) / linha.DoBloco.Value);

    public static string MaisBeneficiarios(int quantos) => $"+ {quantos} beneficiários…";

    public string NotaDosBeneficiarios => matriz.BeneficiariosFora > 0
        ? $"Mostrando os {MatrizDoFluxo.BeneficiariosNaTela} maiores de {matriz.Topo.Count} beneficiários. "
            + "Use a busca por nome ou CNPJ para achar os outros."
        : string.Empty;

    /// <summary>"Resultado do período" e "acumulado", coluna a coluna.</summary>
    public (IReadOnlyList<string> Periodo, IReadOnlyList<string> Acumulado) Resultado()
    {
        var porColuna = matriz.Colunas.Select(c => matriz.Resultado(c.De, c.Ate)).ToList();
        var total = matriz.Resultado(matriz.Periodo.De, matriz.Periodo.Ate);
        decimal? antes = matriz.Anterior is { } a ? matriz.Resultado(a.De, a.Ate) : null;
        var soma = 0m;
        return (
            [
                .. porColuna.Select(Valor), Valor(total), antes is { } x ? Valor(x) : "—",
                antes is { } y ? Valor(total - y) : "—", string.Empty, string.Empty,
            ],
            [.. porColuna.Select(v => Valor(soma += v)), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty]);
    }

    public static string TituloDosLancamentos(NoDaMatriz no, ColunaDaMatriz coluna, IReadOnlyList<LancamentoDoFluxo> lancamentos)
    {
        var entradas = lancamentos.Where(l => l.Entrada).Sum(l => l.Valor);
        var saidas = lancamentos.Where(l => !l.Entrada).Sum(l => l.Valor);
        var total = no.Tipo == TipoDeNo.Resultado ? entradas - saidas : entradas + saidas;
        return $"{no.Rotulo} · {coluna.Descricao} — {Texto.Reais(total)} · {lancamentos.Count} lançamento"
            + (lancamentos.Count == 1 ? string.Empty : "s");
    }

    public static string ValorDoLancamento(LancamentoDoFluxo l) => (l.Entrada ? string.Empty : "−") + Texto.Reais(l.Valor);
}
