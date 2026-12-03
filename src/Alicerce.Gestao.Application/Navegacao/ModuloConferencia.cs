using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloConferencia : IModuloDeMenu
{
    public int Ordem => 50;

    public Area Area { get; } = new("Conferência", "conferencia", TipoDeArea.Analise,
    [
        new Pagina("conferencia/saude", "Saúde dos dados", Telas.Usuarios, NivelAcesso.Lancar, SomenteAdministrador: true),
        new Pagina("conferencia/regras", "Regras", Telas.Usuarios, NivelAcesso.Lancar, SomenteAdministrador: true),
        new Pagina("conferencia/dicionario", "Dicionário de medidas", Telas.Usuarios, NivelAcesso.Lancar, SomenteAdministrador: true),
        new Pagina("conferencia/basedados", "Base de dados", Telas.Usuarios, NivelAcesso.Lancar, SomenteAdministrador: true),
    ]);
}
