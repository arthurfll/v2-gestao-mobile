using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloCompras : IModuloDeMenu
{
    public int Ordem => 40;

    public Area Area { get; } = new("Compras", "compras", TipoDeArea.Analise,
    [
        new Pagina("compras", "Visão geral", Telas.Compras),
    ]);
}
