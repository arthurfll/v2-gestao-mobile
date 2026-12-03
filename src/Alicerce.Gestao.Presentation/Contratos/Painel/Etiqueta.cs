namespace Alicerce.Gestao.Presentation.Contratos.Painel;

/// <summary>A marca curta de uma linha ("2 sem prot.").</summary>
public sealed record Etiqueta(string Texto, string Fundo = CoresDeContratos.Etiqueta, string Cor = CoresDeContratos.TextoDeEtiqueta);
