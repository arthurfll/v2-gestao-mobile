namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <param name="Tipo">Chave do servidor: nova, status, processo, protocolo, valor ou paga.</param>
public sealed record Mudanca(string Tipo, string Texto);
