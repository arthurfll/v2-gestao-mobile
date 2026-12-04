namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="Competencia">Nula quando a obra nunca teve lançamento (diferente de zero lançado).</param>
public sealed record EstoqueNoResultado(int Obra, int Contrato, decimal Valor, DateOnly? Competencia);
