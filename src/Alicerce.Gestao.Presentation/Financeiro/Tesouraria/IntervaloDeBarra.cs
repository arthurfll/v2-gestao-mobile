namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Trecho pintado de um trilho; posições de 0 a 1.</summary>
/// <param name="Cor">Nome do token de cor em Resources/Styles.</param>
/// <param name="Marca">Posição de um traço de referência.</param>
public sealed record IntervaloDeBarra(
    decimal Inicio, decimal Fim, string Cor, bool Tracejado = false, bool Esmaecido = false, decimal? Marca = null);
