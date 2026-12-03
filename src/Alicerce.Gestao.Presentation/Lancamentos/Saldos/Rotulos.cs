using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

internal static class Rotulos
{
    public static string De(CampoDeSaldo campo) => campo switch
    {
        CampoDeSaldo.LimiteChequeEspecial => "Limite ch. especial",
        CampoDeSaldo.LimiteContaGarantida => "Limite c. garantida",
        CampoDeSaldo.UtilizadoChequeEspecial => "Utilizado ch. esp.",
        CampoDeSaldo.UtilizadoContaGarantida => "Utilizado c. gar.",
        CampoDeSaldo.AplicadoBloqueado => "Aplicado bloqueado",
        CampoDeSaldo.AplicadoLivre => "Aplicado livre",
        _ => "Saldo em conta",
    };
}
