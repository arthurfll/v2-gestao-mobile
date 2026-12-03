using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class MontadorDeMenu(IEnumerable<IModuloDeMenu> modulos)
{
    public IReadOnlyList<Area> Montar(Usuario usuario) =>
        [.. modulos.OrderBy(m => m.Ordem)
            .Select(m => m.Area with { Paginas = [.. m.Area.Paginas.Where(p => p.LiberadaPara(usuario))] })
            .Where(a => a.Paginas.Count > 0)];
}
