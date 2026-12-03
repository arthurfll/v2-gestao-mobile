namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Linha de <c>GET /api/contratos</c>.</summary>
public sealed record ResumoDeContrato(
    int Id, int? Num, string? NumeroOficial, string Nome, string? Contratante, SituacaoDoContrato Situacao,
    decimal ValorOriginal, decimal Aditivos, decimal ValorAtualizado, IReadOnlyList<string> Centros,
    IReadOnlyList<string> Cidades)
{
    /// <summary>Até três cidades; o resto vira "+N". A lista completa está na ficha.</summary>
    public string CidadesResumidas => Cidades.Count > 3 ? $"{string.Join(", ", Cidades.Take(3))} +{Cidades.Count - 3}"
        : Cidades.Count == 0 ? "—" : string.Join(", ", Cidades);

    /// <summary>Nulo quando não há vínculo com o ERP.</summary>
    public string? CentrosResumidos => Centros.Count switch
    {
        0 => null,
        1 => Centros[0],
        var n => $"{n} centros",
    };
}
