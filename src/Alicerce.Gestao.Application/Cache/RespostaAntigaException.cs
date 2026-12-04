namespace Alicerce.Gestao.Application.Cache;

/// <summary>Resposta que chegou depois de uma troca de sessão ou de uma escrita que a invalidou.</summary>
public sealed class RespostaAntigaException(bool sessaoTrocada) : Exception("Resposta antiga descartada.")
{
    /// <summary>Verdadeiro: o dado é de outra sessão. Falso: uma escrita o invalidou e vale buscar de novo.</summary>
    public bool SessaoTrocada { get; } = sessaoTrocada;
}
