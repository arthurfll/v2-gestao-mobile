using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Domain.Inicio;

/// <param name="PosicaoBancaria">Nulo enquanto não há saldo bancário lançado.</param>
public sealed record ResumoFinanceiro(
    decimal? PosicaoBancaria, bool FaltaDeCaixa, string Situacao, IReadOnlyList<ResultadoDoMes> Meses)
{
    /// <summary>
    /// Falta de caixa no pior momento do cenário Base (com o limite) e posição de hoje
    /// (<c>resumoTesouraria</c>, frontend/src/paginas/tesouraria/desenho.ts, e paginas/Inicio.tsx).
    /// </summary>
    public static ResumoFinanceiro De(DadosDaTesouraria dados)
    {
        if (dados.Contas.Count == 0)
        {
            return new(null, false, "saldo bancário ainda não lançado", []);
        }

        var caixa = new ProjecaoDeCaixa(dados);
        var projecao = caixa.Projetar(SimulacaoDeCaixa.Padrao, true);
        var falta = Math.Max(0, -(projecao.Menor + caixa.LimiteLivre));
        var semana = caixa.Janela[projecao.SemanaDoMenor].De.ToString("dd/MM", CultureInfo.InvariantCulture);
        return new(
            caixa.PosicaoLiquida,
            falta != 0,
            falta != 0
                ? $"Falta de caixa de {Moeda.Compacto(falta, 1)} na semana de {semana}"
                : "O caixa cobre as próximas 13 semanas",
            [.. dados.Realizado.Select(m => new ResultadoDoMes(
                m.Mes, m.Entradas - m.Saidas, m.Mes.Year == dados.Hoje.Year && m.Mes.Month == dados.Hoje.Month))]);
    }
}
