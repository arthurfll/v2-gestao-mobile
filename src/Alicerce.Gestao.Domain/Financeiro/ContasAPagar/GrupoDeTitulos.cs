namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Linhas do ERP que são a mesma obrigação no mesmo vencimento.</summary>
public sealed record GrupoDeTitulos<T>(
    string Chave,
    string? Identidade,
    OrigemDaIdentidade? Origem,
    DateOnly Vencimento,
    string Erp,
    decimal Valor,
    IReadOnlyList<T> Linhas,
    IReadOnlyList<string> Grupos,
    IReadOnlyList<string> Subgrupos)
    where T : ILinhaDeTitulo;
