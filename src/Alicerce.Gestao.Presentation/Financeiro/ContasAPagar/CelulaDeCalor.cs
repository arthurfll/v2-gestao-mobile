namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <param name="Forca">Opacidade do fundo, de 0 (sem valor) a 0,8.</param>
/// <param name="TextoClaro">Fundo forte: o texto fica branco.</param>
public sealed record CelulaDeCalor(string Texto, double Forca, bool TextoClaro);
