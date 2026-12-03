namespace Alicerce.Gestao.Domain.Autenticacao;

/// <summary>Nível de um perfil em uma tela. A ordem importa: NAO &lt; VER &lt; LANCAR.</summary>
public enum NivelAcesso
{
    Nao = 0,
    Ver = 1,
    Lancar = 2,
}
