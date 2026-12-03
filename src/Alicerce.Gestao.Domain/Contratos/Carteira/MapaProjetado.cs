namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <summary>
/// Mapa do Ceará em coordenadas planas, a partir de zero (frontend/src/paginas/contratos/carteira.ts): a
/// longitude é encolhida pelo cosseno da latitude média. Quem desenha só ajusta ao tamanho disponível.
/// </summary>
public sealed class MapaProjetado
{
    private const double LatitudeMedia = -5.2;
    private readonly Dictionary<string, Coordenada> _centros = new(StringComparer.Ordinal);

    public MapaProjetado(IReadOnlyList<MunicipioDoMapa> municipios)
    {
        var cosseno = Math.Cos(LatitudeMedia * Math.PI / 180);
        Coordenada Plano(Coordenada p) => new(p.X * cosseno, -p.Y);
        var todos = municipios.SelectMany(m => m.Aneis).SelectMany(a => a).Select(Plano).ToList();
        if (todos.Count == 0)
        {
            Municipios = [];
            return;
        }

        var (x0, y0) = (todos.Min(p => p.X), todos.Min(p => p.Y));
        Largura = todos.Max(p => p.X) - x0;
        Altura = todos.Max(p => p.Y) - y0;
        Municipios = [.. municipios.Select(m => new MunicipioProjetado(
            NomeDeMunicipio.Normalizar(m.Nome),
            [.. m.Aneis.Select(a => (IReadOnlyList<Coordenada>)[.. a.Select(Plano).Select(p => new Coordenada(p.X - x0, p.Y - y0))])]))];
        foreach (var municipio in Municipios.Where(m => m.Aneis is [{ Count: > 0 }, ..]))
        {
            var anel = municipio.Aneis[0];
            _centros[municipio.Chave] = new(anel.Average(p => p.X), anel.Average(p => p.Y));
        }
    }

    public static MapaProjetado Vazio { get; } = new([]);

    public IReadOnlyList<MunicipioProjetado> Municipios { get; }

    public double Largura { get; }

    public double Altura { get; }

    /// <summary>Média dos centros dos municípios do contrato; nulo quando nenhum está no mapa.</summary>
    public Coordenada? CentroDe(IEnumerable<string> cidades)
    {
        var centros = cidades.Select(NomeDeMunicipio.Normalizar)
            .Where(_centros.ContainsKey)
            .Select(c => _centros[c])
            .ToList();
        return centros.Count == 0 ? null : new(centros.Average(c => c.X), centros.Average(c => c.Y));
    }
}
