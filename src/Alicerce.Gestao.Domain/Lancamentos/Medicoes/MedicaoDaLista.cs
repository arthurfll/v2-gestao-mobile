using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Linha de <c>GET /api/medicoes</c>. Líquido, pendente, faixa e protocolada vêm calculados.</summary>
public sealed partial record MedicaoDaLista(
    int Id, DateOnly Competencia, int? Bm, TipoDeMedicao Tipo, decimal Valor, decimal? Retencao, string Status,
    bool Protocolada, int ObraId, string Obra, string? CodigoObra, int ContratoId, string Contrato, decimal Liquido,
    decimal Pendente, FaixaAReceber? Faixa, string? StatusProcesso = null, string? Protocolo = null,
    DateOnly? Tramitacao = null, decimal? RecebidoErp = null)
{
    /// <summary>O SIGSOP já registra pagamento, mas o ERP não tem nenhum recebimento desta medição.</summary>
    public bool FaltaLancarNoErp => Pago().IsMatch(StatusProcesso ?? string.Empty) && Pendente > 0 && (RecebidoErp ?? 0) <= 0.005m;

    // O limite de palavra do navegador só considera letras e algarismos sem acento.
    [GeneratedRegex(@"\bpago\b", RegexOptions.IgnoreCase | RegexOptions.ECMAScript)]
    private static partial Regex Pago();
}
