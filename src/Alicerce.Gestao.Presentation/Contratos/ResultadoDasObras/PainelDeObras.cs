using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>A tabela de obras em execução ou finalizadas, em cartões.</summary>
public sealed record PainelDeObras(string Titulo, string Subtitulo, IReadOnlyList<ItemDeContratos> Itens, ItemDeContratos Total, string Nota)
{
    public bool TemNota => Nota.Length > 0;

    public bool Vazio => Itens.Count == 0;
}
