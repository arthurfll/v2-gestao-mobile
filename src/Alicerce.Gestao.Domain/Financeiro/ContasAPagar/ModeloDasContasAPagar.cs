namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Os títulos classificados uma vez por resposta; filtros e visões partem daqui.</summary>
public sealed class ModeloDasContasAPagar
{
    private readonly Dictionary<string, string> _nomes = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<string>> _outros = new(StringComparer.Ordinal);

    public ModeloDasContasAPagar(DadosDasContasAPagar dados)
    {
        Dados = dados;
        Titulos =
        [
            .. dados.Titulos.Select(t => new TituloClassificado(
                t, GruposDeTitulo.EDivida(t.Grupo),
                Prioridades.Classificar(t.Grupo, t.Subgrupo, t.Vencimento, dados.Hoje), ChaveDoCredor(t))),
        ];
        foreach (var credor in Titulos.GroupBy(t => t.Credor, StringComparer.Ordinal))
        {
            var porNome = credor.GroupBy(t => t.Titulo.Fornecedor, StringComparer.Ordinal)
                .Select(n => (Nome: n.Key, Valor: n.Sum(t => t.Titulo.Valor))).ToList();
            _nomes[credor.Key] = porNome.OrderByDescending(n => n.Valor).First().Nome;
            _outros[credor.Key] = [.. porNome.Select(n => n.Nome)];
        }

        Ativos = Titulos.Where(t => t.Titulo.Vencimento >= dados.Hoje).Select(t => t.Credor).ToHashSet(StringComparer.Ordinal);
    }

    public DadosDasContasAPagar Dados { get; }

    public DateOnly Hoje => Dados.Hoje;

    public IReadOnlyList<TituloClassificado> Titulos { get; }

    /// <summary>Fornecedores que ainda vendem para a obra (têm título a vencer).</summary>
    public IReadOnlySet<string> Ativos { get; }

    /// <summary>Saldo em conta mais o que sobra de limite.</summary>
    public decimal Caixa => Dados.Caixa.EmConta + Dados.Caixa.Folga;

    public string NomeDoCredor(string chave) => _nomes.GetValueOrDefault(chave, chave);

    /// <summary>Todos os nomes do fornecedor no ERP, quando há mais de um.</summary>
    public IReadOnlyList<string> NomesNoErp(string chave) =>
        _outros.TryGetValue(chave, out var nomes) && nomes.Count > 1 ? nomes : [];

    private static string ChaveDoCredor(Titulo t) =>
        t.Documento.Length == 0 ? "N:" + t.Fornecedor.ToUpperInvariant().Trim()
        : t.Documento.Length == 14 ? t.Documento[..8]
        : t.Documento;
}
