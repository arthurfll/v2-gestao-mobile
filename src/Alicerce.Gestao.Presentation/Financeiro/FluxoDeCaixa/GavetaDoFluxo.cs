namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Os lançamentos por trás de um número.</summary>
public sealed record GavetaDoFluxo(string Titulo, string Nota, IReadOnlyList<ItemDeLancamento> Itens)
{
    public bool TemNota => Nota.Length > 0;
}
