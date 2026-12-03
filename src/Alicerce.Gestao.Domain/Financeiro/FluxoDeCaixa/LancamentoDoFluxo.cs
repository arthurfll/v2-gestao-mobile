namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Um lançamento da gaveta (e da futura exportação): saída ou entrada.</summary>
public sealed record LancamentoDoFluxo(
    DateOnly Data,
    bool Entrada,
    string Nome,
    decimal Valor,
    string Tipo,
    string Obra,
    string Grupo,
    string Numero,
    string Erp,
    string Historico,
    string? Beneficiario = null)
{
    /// <summary>Os lançamentos de uma linha da matriz em uma coluna, do maior para o menor.</summary>
    public static IReadOnlyList<LancamentoDoFluxo> De(ModeloDoFluxo modelo, NoDaMatriz no, ColunaDaMatriz coluna) =>
    [
        .. no.Entradas.Where(e => e.Data >= coluna.De && e.Data <= coluna.Ate).Select(Da)
            .Concat(no.Saidas.Where(s => s.Data >= coluna.De && s.Data <= coluna.Ate).Select(s => Da(modelo, s)))
            .OrderByDescending(l => l.Valor),
    ];

    private static LancamentoDoFluxo Da(Entrada e) => new(
        e.Data, true, e.Cliente, e.Valor,
        e.Tipo == TiposDeEntrada.Obra ? "Recebimento de obra"
            : e.Tipo == TiposDeEntrada.Emprestimo ? "Captação de empréstimo" : "Outra entrada",
        e.Centro, e.Assunto, string.Empty, ErpsDoFluxo.Nome(e.Erp), e.Historico);

    private static LancamentoDoFluxo Da(ModeloDoFluxo modelo, Saida s) => new(
        s.Data, false, modelo.Nome(s.Beneficiario), s.Valor, TiposDeDespesa.Nome(s.Tipo), s.Obra,
        s.Grupo + (s.Subgrupo.Length > 0 ? " · " + s.Subgrupo : string.Empty), s.Numero, ErpsDoFluxo.Nome(s.Erp), s.Historico,
        s.Beneficiario);
}
