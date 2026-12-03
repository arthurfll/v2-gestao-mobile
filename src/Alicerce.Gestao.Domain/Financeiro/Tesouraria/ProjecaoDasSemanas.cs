namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>As 13 semanas de um cenário; cada lista tem uma posição por semana.</summary>
public sealed record ProjecaoDasSemanas(
    IReadOnlyList<decimal> Entradas,
    IReadOnlyList<decimal> Saidas,
    IReadOnlyList<decimal> GastoEstimado,
    IReadOnlyList<decimal> MedicaoEstimada,
    IReadOnlyList<decimal> Atrasados,
    IReadOnlyList<decimal> Saldo,
    decimal Menor,
    int SemanaDoMenor,
    decimal TotalDeAtrasados,
    decimal GastoMedio,
    IReadOnlyList<decimal> GastoQueSai,
    IReadOnlyList<decimal> MedicaoQueSai,
    IReadOnlyList<decimal> LancadoQueSai,
    IReadOnlyList<decimal> Desmobilizacao);
