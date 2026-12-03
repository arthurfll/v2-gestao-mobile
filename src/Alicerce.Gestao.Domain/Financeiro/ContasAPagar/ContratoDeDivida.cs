namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Um contrato: mesmo fornecedor e mesmo início de histórico. Taxa, saldo devedor e juros são estimativas.</summary>
/// <param name="Parcelas">Em ordem de vencimento.</param>
/// <param name="Parcela">Mediana das parcelas.</param>
/// <param name="Contratado">Valor contratado escrito no histórico.</param>
/// <param name="TotalDeParcelas">Número de parcelas escrito no histórico.</param>
/// <param name="Taxa">Taxa implícita ao mês.</param>
public sealed record ContratoDeDivida(
    string Credor,
    string Fornecedor,
    string Historico,
    bool Financiamento,
    string? GrupoNoErp,
    CreditoNoCaixa? Credito,
    IReadOnlyList<Titulo> Parcelas,
    decimal Saldo,
    Titulo Proxima,
    DateOnly Fim,
    int Vencidas,
    decimal Parcela,
    decimal? Contratado,
    int? TotalDeParcelas,
    int? Pagas,
    double? Taxa,
    decimal? SaldoDevedor,
    bool Giro)
{
    /// <summary>Juros do mês ≈ saldo devedor × taxa.</summary>
    public decimal? Juros => Taxa is { } i && SaldoDevedor is { } sd ? (decimal)i * sd : null;

    /// <summary>Saldo devedor estimado ou, sem estimativa, as parcelas que faltam.</summary>
    public decimal SaldoOuParcelas => SaldoDevedor ?? Saldo;

    public string Tipo => Financiamento ? "Financiamento" : "Empréstimo";
}
