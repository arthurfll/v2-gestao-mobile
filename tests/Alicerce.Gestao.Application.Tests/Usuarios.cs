using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Tests;

internal static class Usuarios
{
    public static Usuario Criar(
        string email = "a@exemplo.com", string perfil = "X", EtapaLogin etapa = EtapaLogin.Ok,
        params (string Tela, NivelAcesso Nivel)[] permissoes) =>
        new("Nome", email, perfil, false, etapa, EscopoObras.Todas, permissoes.ToDictionary(p => p.Tela, p => p.Nivel));
}
