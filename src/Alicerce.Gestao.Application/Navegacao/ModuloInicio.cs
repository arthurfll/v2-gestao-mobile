using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloInicio : IModuloDeMenu
{
    public int Ordem => 10;

    public Area Area { get; } = new("Início", "inicio", TipoDeArea.Analise,
    [
        new Pagina("inicio", "Visão geral", Telas.Inicio),
    ]);
}
