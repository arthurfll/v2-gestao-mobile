namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <param name="Numero">Mês (1 a 12) ou trimestre (1 a 4).</param>
public sealed record PeriodoEscolhido(TipoDePeriodo Tipo, int Numero = 0, DateOnly? De = null, DateOnly? Ate = null)
{
    public static PeriodoEscolhido AnoAteHoje { get; } = new(TipoDePeriodo.AnoAteHoje);
}
