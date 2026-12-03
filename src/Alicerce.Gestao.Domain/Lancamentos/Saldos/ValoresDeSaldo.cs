namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <summary>Valores de uma conta em um dia, com as mesmas fórmulas da planilha (paginas/SaldoBancario.tsx).</summary>
public sealed record ValoresDeSaldo(
    decimal LimiteChequeEspecial = 0,
    decimal LimiteContaGarantida = 0,
    decimal UtilizadoChequeEspecial = 0,
    decimal UtilizadoContaGarantida = 0,
    decimal AplicadoBloqueado = 0,
    decimal AplicadoLivre = 0,
    decimal SaldoEmConta = 0)
{
    public static ValoresDeSaldo Zero { get; } = new();

    public decimal LimiteTotal => LimiteChequeEspecial + LimiteContaGarantida;

    public decimal LimiteUtilizado => UtilizadoChequeEspecial + UtilizadoContaGarantida;

    public decimal LimiteDisponivel => LimiteTotal - LimiteUtilizado;

    public decimal SaldoComLimite => LimiteDisponivel + AplicadoLivre + SaldoEmConta;

    public decimal this[CampoDeSaldo campo] => campo switch
    {
        CampoDeSaldo.LimiteChequeEspecial => LimiteChequeEspecial,
        CampoDeSaldo.LimiteContaGarantida => LimiteContaGarantida,
        CampoDeSaldo.UtilizadoChequeEspecial => UtilizadoChequeEspecial,
        CampoDeSaldo.UtilizadoContaGarantida => UtilizadoContaGarantida,
        CampoDeSaldo.AplicadoBloqueado => AplicadoBloqueado,
        CampoDeSaldo.AplicadoLivre => AplicadoLivre,
        CampoDeSaldo.SaldoEmConta => SaldoEmConta,
        _ => throw new ArgumentOutOfRangeException(nameof(campo)),
    };

    public static ValoresDeSaldo De(Func<CampoDeSaldo, decimal> valor) => new(
        valor(CampoDeSaldo.LimiteChequeEspecial),
        valor(CampoDeSaldo.LimiteContaGarantida),
        valor(CampoDeSaldo.UtilizadoChequeEspecial),
        valor(CampoDeSaldo.UtilizadoContaGarantida),
        valor(CampoDeSaldo.AplicadoBloqueado),
        valor(CampoDeSaldo.AplicadoLivre),
        valor(CampoDeSaldo.SaldoEmConta));

    public static ValoresDeSaldo Somar(IEnumerable<ValoresDeSaldo> lista) =>
        lista.Aggregate(Zero, (total, v) => De(c => total[c] + v[c]));

    /// <summary>Mudou em relação ao dia anterior (mesma folga de meio centavo da web).</summary>
    public static bool Mudou(decimal atual, decimal anterior) => Math.Abs(atual - anterior) > 0.004m;
}
