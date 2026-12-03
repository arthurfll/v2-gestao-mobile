namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

public sealed record DadosDoAditivo(int? Numero, DateOnly? Data, decimal Valor, string? Descricao);
