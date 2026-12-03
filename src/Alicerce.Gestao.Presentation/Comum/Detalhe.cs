namespace Alicerce.Gestao.Presentation.Comum;

/// <summary>O que na web é dica ao passar o mouse: abre com um toque.</summary>
public sealed record Detalhe(string Titulo, IReadOnlyList<LinhaDeDetalhe> Linhas, string? Nota = null)
{
    public bool TemNota => Nota is not null;

    public bool TemLinhas => Linhas.Count > 0;
}
