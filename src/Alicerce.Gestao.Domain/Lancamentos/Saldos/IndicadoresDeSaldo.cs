namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <summary>Os quatro indicadores do topo do lançamento. Os ajustes entram só no saldo com limite.</summary>
public sealed record IndicadoresDeSaldo(decimal SaldoEmConta, decimal LimiteDisponivel, decimal SaldoComLimite, decimal AplicadoBloqueado)
{
    public static IndicadoresDeSaldo Calcular(IEnumerable<ValoresDeSaldo> contas, decimal ajustes)
    {
        var total = ValoresDeSaldo.Somar(contas);
        return new(total.SaldoEmConta, total.LimiteDisponivel, total.SaldoComLimite + ajustes, total.AplicadoBloqueado);
    }
}
