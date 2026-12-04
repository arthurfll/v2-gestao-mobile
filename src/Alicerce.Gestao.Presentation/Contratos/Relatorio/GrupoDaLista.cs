using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.Relatorio;

/// <summary>Uma obra (medições) ou um processo (reajuste) com os seus BMs.</summary>
public sealed class GrupoDaLista(string rotulo, string subtotal, IEnumerable<ItemDeContratos> linhas)
    : List<ItemDeContratos>(linhas)
{
    public string Rotulo => rotulo;

    public string Subtotal => subtotal;
}
