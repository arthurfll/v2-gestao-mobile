namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>O detalhe de um título ou de um contrato, em tela cheia.</summary>
public sealed record Ficha(string Titulo, IReadOnlyList<CampoDaFicha> Campos, string TituloDasLinhas, IReadOnlyList<CampoDaFicha> Linhas)
{
    public bool TemLinhas => Linhas.Count > 0;
}
