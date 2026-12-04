namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="TiraConfianca">Deixa a margem não confiável.</param>
/// <param name="Gravidade">Zero é só informação.</param>
public sealed record AvisoDaObra(string Rotulo, string Texto, bool TiraConfianca, int Gravidade);
