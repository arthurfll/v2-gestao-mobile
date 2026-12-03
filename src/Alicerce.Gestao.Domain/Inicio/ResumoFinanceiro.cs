namespace Alicerce.Gestao.Domain.Inicio;

public sealed record ResumoFinanceiro(
    decimal PosicaoBancaria, bool FaltaDeCaixa, string Situacao, IReadOnlyList<ResultadoDoMes> Meses);
