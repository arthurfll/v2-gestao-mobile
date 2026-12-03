namespace Alicerce.Gestao.Presentation.Comum.Graficos;

/// <param name="Marcador">Valor da linha tracejada de comparação nesta coluna.</param>
/// <param name="Nota">Texto curto sobre a coluna.</param>
public sealed record Coluna(
    string Rotulo, IReadOnlyList<Segmento> Segmentos, bool Parcial = false, decimal? Marcador = null, string? Nota = null);
