namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <param name="Quando">Horário de Fortaleza, como o servidor o envia.</param>
/// <param name="Carga">A carga inicial da migração não conta como mudança.</param>
public sealed record UltimaMudanca(DateTime Quando, string Autor, string Texto, bool Carga);
