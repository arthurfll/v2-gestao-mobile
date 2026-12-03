namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>O que <c>GET /api/fluxo</c> devolve: o caixa realizado desde jan/2025. Filtros, matriz e ficha são do cliente.</summary>
public sealed record DadosDoFluxo(
    DateOnly Hoje,
    IReadOnlyList<Saida> Saidas,
    IReadOnlyList<Entrada> Entradas,
    IReadOnlyDictionary<string, Beneficiario> Beneficiarios,
    IReadOnlyList<string> CentrosExcluidos);
