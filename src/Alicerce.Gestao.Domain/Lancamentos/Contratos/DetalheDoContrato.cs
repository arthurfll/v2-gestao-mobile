using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Resposta de <c>GET /api/contratos/{id}</c>.</summary>
public sealed record DetalheDoContrato(
    int Id, DadosDoContrato Dados, decimal ValorAtualizado, IReadOnlyList<Aditivo> Aditivos,
    IReadOnlyList<CentroDeCusto> Centros, IReadOnlyList<string> Cidades, IReadOnlyList<EventoDoHistorico> Historico,
    bool PodeEditar)
{
    public decimal TotalDosAditivos => Aditivos.Sum(a => a.Valor);

    public string Titulo => (!string.IsNullOrEmpty(Dados.NumeroOficial) ? $"Contrato {Dados.NumeroOficial} · "
        : Dados.Num is > 0 ? $"Nº {Dados.Num} · " : string.Empty) + Dados.Nome;
}
