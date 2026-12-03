namespace Alicerce.Gestao.Presentation.Comum.Graficos;

/// <param name="Cor">Nome do token de cor em Resources/Styles.</param>
public sealed record Segmento(decimal Valor, string Cor, bool Hachurado = false);
