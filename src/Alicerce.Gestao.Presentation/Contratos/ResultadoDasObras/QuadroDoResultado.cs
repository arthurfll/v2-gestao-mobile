using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>O topo de uma visão: a frase que a resume e os indicadores.</summary>
public sealed record QuadroDoResultado(string Manchete, IReadOnlyList<IndicadorViewModel> Indicadores);
