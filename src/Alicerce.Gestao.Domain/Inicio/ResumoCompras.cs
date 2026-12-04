namespace Alicerce.Gestao.Domain.Inicio;

/// <param name="GastoNoAno">Nulo quando o servidor não informou.</param>
public sealed record ResumoCompras(decimal? GastoNoAno, bool Indisponivel, string Situacao);
