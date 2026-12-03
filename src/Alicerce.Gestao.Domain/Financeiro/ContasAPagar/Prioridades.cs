namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>
/// Prioridade de pagamento (decisão de 30/11/2026, no lugar da de 24/09): a natureza do gasto decide, LINHA A
/// LINHA. Não adiável = impostos, parcelas de banco e folha. Insumo crítico = o que para a obra (betuminoso,
/// brita/cimento, combustível, locação), separado em a vencer, em atraso (até 90 dias) e vencido há mais de 90
/// dias (conferir se falta baixa no ERP ou se há acordo). O resto é negociável. A regra antiga exigia que o
/// fornecedor tivesse título a vencer e por isso rebaixava justamente quem estava atrasado.
/// Origem: frontend/src/paginas/contaspagar/desenho.ts.
/// </summary>
public static class Prioridades
{
    public const string NaoAdiavel = "nao";
    public const string CriticoEmAtraso = "atraso";
    public const string CriticoAVencer = "crit";
    public const string CriticoAConferir = "conf";
    public const string Negociavel = "neg";
    public const int DiasParaConferir = 90;

    private static readonly HashSet<string> NaoAdia = new(StringComparer.Ordinal)
    {
        GruposDeTitulo.Emprestimos, GruposDeTitulo.Financiamentos, "Tributos", "Pessoal", "Encargos Sociais",
    };

    private static readonly HashSet<string> Criticos = new(StringComparer.Ordinal)
    {
        "Material Betuminoso", "Materiais básicos", "Combustiveis e lubrificantes", "Locações e aluguéis",
    };

    /// <summary>A ordem é a das barras empilhadas, do filtro e da legenda.</summary>
    public static IReadOnlyList<Prioridade> Todas { get; } =
    [
        new(NaoAdiavel, "Não adiável"), new(CriticoEmAtraso, "Crítico em atraso"), new(CriticoAVencer, "Crítico a vencer"),
        new(CriticoAConferir, "Crítico +90 d: conferir"), new(Negociavel, "Negociável"),
    ];

    public static string Nome(string chave) => Todas[Posicao(chave)].Nome;

    public static int Posicao(string chave)
    {
        for (var i = 0; i < Todas.Count; i++)
        {
            if (Todas[i].Chave == chave)
            {
                return i;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(chave), chave, "Prioridade desconhecida.");
    }

    public static string Classificar(string grupo, string subgrupo, DateOnly vencimento, DateOnly hoje) =>
        NaoAdia.Contains(grupo) ? NaoAdiavel
        : !Criticos.Contains(subgrupo) ? Negociavel
        : vencimento >= hoje ? CriticoAVencer
        : hoje.DayNumber - vencimento.DayNumber > DiasParaConferir ? CriticoAConferir
        : CriticoEmAtraso;
}
