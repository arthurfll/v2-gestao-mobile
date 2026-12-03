namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <summary>Colunas digitáveis, na ordem da planilha (<c>CAMPOS</c>, paginas/SaldoBancario.tsx).</summary>
public enum CampoDeSaldo
{
    LimiteChequeEspecial,
    LimiteContaGarantida,
    UtilizadoChequeEspecial,
    UtilizadoContaGarantida,
    AplicadoBloqueado,
    AplicadoLivre,
    SaldoEmConta,
}
