using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloAdministracao : IModuloDeMenu
{
    public int Ordem => 70;

    public Area Area { get; } = new("Administração", "administracao", TipoDeArea.Administracao,
    [
        new Pagina("admin/usuarios", "Usuários", Telas.Usuarios, NivelAcesso.Lancar),
        new Pagina("admin/perfis", "Perfis e permissões", Telas.Usuarios, NivelAcesso.Lancar),
        new Pagina("admin/filtros", "Filtros e regras", Telas.Usuarios, NivelAcesso.Lancar, SomenteAdministrador: true),
        new Pagina("admin/historico", "Histórico", Telas.Usuarios, NivelAcesso.Lancar),
    ]);
}
