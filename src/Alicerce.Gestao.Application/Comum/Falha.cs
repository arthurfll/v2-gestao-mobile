namespace Alicerce.Gestao.Application.Comum;

/// <summary>Falha esperada de uma operação, com a mensagem que a tela mostra.</summary>
public sealed record Falha(TipoDeFalha Tipo, string Mensagem);
