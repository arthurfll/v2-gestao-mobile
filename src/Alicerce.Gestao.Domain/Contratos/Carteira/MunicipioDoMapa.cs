namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <summary>Um município de <c>mapa-ce.json</c>: o primeiro anel é o contorno principal.</summary>
public sealed record MunicipioDoMapa(string Nome, IReadOnlyList<IReadOnlyList<Coordenada>> Aneis);
