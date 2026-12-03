using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>O que o ERP, o robô SOP e a migração deixaram para alguém resolver (inventado).</summary>
internal sealed partial class CadastrosEmMemoria
{
    public List<NotaSemMedicao> Notas { get; } = [];

    public List<ObraSemCadastro> SemCadastro { get; } = [];

    public List<ItemDaConferencia> Conferencia { get; } = [];

    /// <summary>Medição ligada a cada item da conferência.</summary>
    public Dictionary<int, int> MedicaoDaConferencia { get; } = [];

    private void SemearPendencias(DateOnly mes)
    {
        Notas.Add(new(101, "331", mes.AddDays(1), 145_000m, 133_400m, 133_400m, 11_600m,
            "REFERENTE A 8A MEDICAO DA OBRA MODELO NORTE, NOTA DE EMPENHO: 5150. Texto inventado para o modo simulado.",
            1, "Consórcio Fictício", 1, "Obra Modelo Norte", 8, mes.AddMonths(-1), TipoDeMedicao.Medicao, "5150"));
        Notas.Add(new(105, "77", mes.AddMonths(-1).AddDays(9), 18_500m, 18_500m, 0m, 0m, null,
            null, null, null, null, null, null, TipoDeMedicao.Medicao, null));

        SemCadastro.Add(new("NOVA-123", "RODOVIAS", "PAVIMENTACAO FICTICIA DE TRECHO INVENTADO NO MUNICIPIO DE CIDADE ALFA",
            [new(1, "2026-10"), new(2, "2026-11")]));

        Conferencia.Add(new(1, mes.AddMonths(-5), TipoDeMedicao.Medicao, null, 120_000m,
            SituacaoDaConferencia.SoRelatorio, DecisaoDaConferencia.Pendente, "Areninha Exemplo", "Contrato Exemplo"));
        Conferencia.Add(new(2, mes.AddMonths(-3), TipoDeMedicao.Medicao, 198_000m, null,
            SituacaoDaConferencia.SoLista, DecisaoDaConferencia.Pendente, "Obra Modelo Sul", "Consórcio Fictício"));
        Conferencia.Add(new(3, mes.AddMonths(-4), TipoDeMedicao.Reajuste, 61_700m, 70_000m,
            SituacaoDaConferencia.ValorDiferente, DecisaoDaConferencia.Ambas, "Obra Modelo Norte", "Consórcio Fictício",
            "Administração Fictícia", _relogio.GetUtcNow().AddDays(-60)));
        MedicaoDaConferencia[1] = 6;
        MedicaoDaConferencia[2] = 4;
        MedicaoDaConferencia[3] = 7;
    }
}
