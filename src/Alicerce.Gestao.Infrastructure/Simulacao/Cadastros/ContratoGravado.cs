using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

internal sealed class ContratoGravado(int id, DadosDoContrato dados)
{
    public int Id => id;

    public DadosDoContrato Dados { get; set; } = dados;

    public List<Aditivo> Aditivos { get; } = [];

    /// <summary>Centro e se o vínculo está ativo: nada é apagado.</summary>
    public Dictionary<int, bool> Centros { get; } = [];

    public Dictionary<string, bool> Cidades { get; } = new(StringComparer.Ordinal);

    public List<EventoDoHistorico> Historico { get; } = [];

    public decimal ValorAtualizado => Dados.ValorOriginal + Aditivos.Sum(a => a.Valor);

    public IEnumerable<int> CentrosAtivos => Centros.Where(c => c.Value).Select(c => c.Key);

    public IReadOnlyList<string> CidadesAtivas => [.. Cidades.Where(c => c.Value).Select(c => c.Key).Order(StringComparer.CurrentCulture)];
}
