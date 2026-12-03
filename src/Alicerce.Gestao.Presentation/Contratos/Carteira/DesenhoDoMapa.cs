using Alicerce.Gestao.Domain.Contratos.Carteira;

namespace Alicerce.Gestao.Presentation.Contratos.Carteira;

/// <summary>O mapa pronto para desenhar. O App só ajusta ao tamanho e desenha.</summary>
public sealed record DesenhoDoMapa(
    MapaProjetado Mapa,
    IReadOnlySet<string> ComObra,
    IReadOnlySet<string> Selecionados,
    IReadOnlyList<BolhaDoMapa> Bolhas,
    string Descricao)
{
    public static DesenhoDoMapa Vazio { get; } =
        new(MapaProjetado.Vazio, new HashSet<string>(), new HashSet<string>(), [], string.Empty);
}
