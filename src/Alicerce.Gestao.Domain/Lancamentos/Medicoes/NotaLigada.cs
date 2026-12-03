namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <param name="Regra">Como a nota se ligou: DIGITADA, VALOR ou TEXTO.</param>
public sealed record NotaLigada(string Numero, string Regra, decimal Valor, decimal Aberto, string? Empenho);
