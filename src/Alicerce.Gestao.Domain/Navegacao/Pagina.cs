using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Domain.Navegacao;

/// <summary>Uma página do menu e o que é preciso para vê-la (frontend/src/App.tsx).</summary>
public sealed record Pagina(
    string Rota,
    string Titulo,
    string Tela,
    NivelAcesso Nivel = NivelAcesso.Ver,
    bool SomenteAdministrador = false)
{
    public bool LiberadaPara(Usuario usuario)
    {
        // A leitura da Administração vale também para o Super Admin, qualquer que seja o perfil.
        var temNivel = usuario.Pode(Tela, Nivel) || (usuario.Superadmin && Tela == Telas.Usuarios);
        return temNivel && (!SomenteAdministrador || usuario.Administrador);
    }
}
