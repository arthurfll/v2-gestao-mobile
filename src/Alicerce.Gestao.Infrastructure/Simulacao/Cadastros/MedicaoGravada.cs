using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

internal sealed class MedicaoGravada(int id, DadosDaMedicao dados, decimal? retencao)
{
    public int Id => id;

    public DadosDaMedicao Dados { get; set; } = dados;

    /// <summary>Retrato calculado na gravação.</summary>
    public decimal? Retencao { get; set; } = retencao;

    public decimal? RecebidoErp { get; init; }

    public DateOnly? Tramitacao { get; init; }

    public bool ComposicaoPendente { get; init; }

    public IReadOnlyList<NotaLigada> Notas { get; init; } = [];

    /// <summary>Do mais antigo ao mais novo.</summary>
    public List<EventoDoHistorico> Historico { get; } = [];
}
