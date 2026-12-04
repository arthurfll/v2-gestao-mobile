namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="De">Onde a barra começa na cascata.</param>
/// <param name="Ate">Onde termina.</param>
public sealed record PassoDaCascata(string Nome, decimal Valor, TipoDePasso Tipo, decimal De, decimal Ate);
