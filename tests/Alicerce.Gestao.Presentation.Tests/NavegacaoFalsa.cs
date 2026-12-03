using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

internal sealed class NavegacaoFalsa : INavegacao
{
    public List<Raiz> Raizes { get; } = [];

    public void IrPara(Raiz raiz) => Raizes.Add(raiz);
}
