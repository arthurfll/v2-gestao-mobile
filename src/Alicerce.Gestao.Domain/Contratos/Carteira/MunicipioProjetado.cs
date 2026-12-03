namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <param name="Chave">Nome normalizado.</param>
public sealed record MunicipioProjetado(string Chave, IReadOnlyList<IReadOnlyList<Coordenada>> Aneis);
