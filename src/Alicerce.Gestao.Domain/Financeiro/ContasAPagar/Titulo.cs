namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Um título em aberto, como o servidor entrega (uma linha do ERP).</summary>
/// <param name="Documento">CNPJ/CPF do fornecedor. Nunca é identidade da nota.</param>
/// <param name="ChaveDocumento">Identidade documental explícita, "&lt;ERP&gt;:&lt;identificador&gt;".</param>
/// <param name="ChaveObrigacao">Reserva "G90T:…" ou "IKN:…", usada só sem a chave documental.</param>
/// <param name="GrupoNoErp">Nas linhas de dívida, o grupo como está no ERP.</param>
/// <param name="Credito">Crédito no caixa que fez o contrato ser classificado como empréstimo.</param>
public sealed record Titulo(
    DateOnly Vencimento,
    decimal Valor,
    string Fornecedor,
    string Obra,
    string Grupo,
    string Subgrupo,
    string Numero,
    string Historico,
    string Erp,
    string Documento,
    string Empresa = "",
    string ChaveDocumento = "",
    string ChaveObrigacao = "",
    string? GrupoNoErp = null,
    CreditoNoCaixa? Credito = null) : ILinhaDeTitulo
{
    Titulo ILinhaDeTitulo.Titulo => this;
}
