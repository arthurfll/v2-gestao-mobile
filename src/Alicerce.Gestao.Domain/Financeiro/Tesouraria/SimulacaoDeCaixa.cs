namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Premissas do cenário mais os controles de "Simular".</summary>
/// <param name="AtrasoDias">Atraso da SOP.</param>
/// <param name="AdiarSemanas">Empurra só o que pode esperar.</param>
/// <param name="AnteciparPorcento">Parte das medições protocoladas antecipada no banco.</param>
/// <param name="JurosAoMes">Juros da antecipação, em % ao mês.</param>
public sealed record SimulacaoDeCaixa(
    Premissas Premissas, int AtrasoDias, int AdiarSemanas, int AnteciparPorcento, decimal JurosAoMes,
    bool Reajustes, IReadOnlyList<FimDeObra> Fins)
{
    public static SimulacaoDeCaixa Padrao { get; } = new(CenarioDeCaixa.Base.Premissas, 0, 0, 0, 2.5m, false, []);

    /// <summary>O cenário cujas premissas estão em uso; nulo quando foram mexidas.</summary>
    public CenarioDeCaixa? Cenario => CenarioDeCaixa.Todos.FirstOrDefault(c => c.Premissas == Premissas);

    public bool Mexeu => AtrasoDias != 0 || AdiarSemanas != 0 || AnteciparPorcento != 0 || Reajustes || Fins.Count > 0;

    /// <summary>A mesma escolha sem os controles de "Simular", para comparar.</summary>
    public SimulacaoDeCaixa SemSimular() =>
        this with { AtrasoDias = 0, AdiarSemanas = 0, AnteciparPorcento = 0, Reajustes = false, Fins = [] };
}
