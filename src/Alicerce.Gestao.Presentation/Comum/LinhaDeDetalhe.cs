namespace Alicerce.Gestao.Presentation.Comum;

/// <param name="Cor">Nome do token de cor da legenda; nulo quando a linha não tem marca.</param>
public sealed record LinhaDeDetalhe(string Rotulo, string Valor, string? Cor = null);
