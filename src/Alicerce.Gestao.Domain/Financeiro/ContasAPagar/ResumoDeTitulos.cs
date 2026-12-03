namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Um grupo para exibição: textos distintos das linhas, sem escolher uma alocação.</summary>
public sealed record ResumoDeTitulos(
    string Chave,
    string? Identidade,
    OrigemDaIdentidade? Origem,
    DateOnly Vencimento,
    string Erp,
    decimal Valor,
    string Fornecedor,
    string Documento,
    string Obra,
    string Grupo,
    string Subgrupo,
    string Numero,
    string Historico,
    string Empresa,
    int Quantidade);
