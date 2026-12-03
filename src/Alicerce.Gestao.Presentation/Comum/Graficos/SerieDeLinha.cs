namespace Alicerce.Gestao.Presentation.Comum.Graficos;

/// <param name="Cor">Nome do token de cor em Resources/Styles.</param>
public sealed record SerieDeLinha(IReadOnlyList<decimal> Valores, string Cor, bool Tracejada = false);
