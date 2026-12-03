namespace Alicerce.Gestao.Application.Cache;

/// <summary>Resposta que chegou depois de uma troca de sessão ou de uma escrita que a invalidou.</summary>
public sealed class RespostaAntigaException() : Exception("Resposta antiga descartada.");
