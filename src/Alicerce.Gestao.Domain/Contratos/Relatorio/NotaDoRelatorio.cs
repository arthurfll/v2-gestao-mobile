namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

public sealed record NotaDoRelatorio(string? Numero, DateOnly? Data, decimal Valor, decimal Liquido, decimal Aberto);
