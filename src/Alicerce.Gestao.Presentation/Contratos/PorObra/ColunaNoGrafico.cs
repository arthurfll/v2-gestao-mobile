using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.Presentation.Contratos.PorObra;

/// <param name="SubRotulo">Segunda linha do eixo (o mês, quando a coluna é uma medição).</param>
/// <param name="Contorno">Reajuste: contorno tracejado.</param>
/// <param name="Nota">O que falta receber, escrito sobre a coluna.</param>
public sealed record ColunaNoGrafico(
    string Rotulo, string? SubRotulo, IReadOnlyList<Segmento> Segmentos, bool Contorno, decimal Total, string? Nota);
