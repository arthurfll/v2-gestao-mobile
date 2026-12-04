using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Contratos.Relatorio;

/// <summary>Um indicador que filtra a lista ao toque.</summary>
public sealed record CartaoDoRelatorio(string Rotulo, string Valor, string Legenda, bool Marcado, ICommand Alternar)
{
    // A marcação não fica só na cor.
    public string Marca => Marcado ? "✓ filtrando a lista" : string.Empty;

    public string Descricao => $"{Rotulo}: {Valor}. {Legenda}{(Marcado ? ". Filtro ligado" : string.Empty)}";
}
