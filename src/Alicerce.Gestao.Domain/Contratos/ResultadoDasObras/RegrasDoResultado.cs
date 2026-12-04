namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Regras puras da tela, testadas na web (teste_resultado_reajustes_fase5.test.ts).</summary>
public static class RegrasDoResultado
{
    /// <summary>
    /// Ordena pela margem disponível. A indisponível não é "pior": fica depois das mensuráveis (<c>compararMargem</c>).
    /// </summary>
    public static int CompararMargem(decimal? a, decimal? b) =>
        a is null ? (b is null ? 0 : 1) : b is null ? -1 : a.Value.CompareTo(b.Value);

    /// <summary>Tendência dos últimos 3 meses: o bloqueio nunca influencia a direção (<c>tendencia3</c>).</summary>
    public static SituacaoDaTendencia Tendencia(decimal? ultimos3, decimal? periodo, bool bloqueio3, bool bloqueio)
    {
        if (bloqueio3)
        {
            return SituacaoDaTendencia.AConferir;
        }

        if (ultimos3 is not { } recente)
        {
            return SituacaoDaTendencia.SemDados;
        }

        if (bloqueio || periodo is not { } total)
        {
            return SituacaoDaTendencia.SemComparacao;
        }

        var diferenca = recente - total;
        return diferenca > 0.05m ? SituacaoDaTendencia.Melhorando
            : diferenca < -0.05m ? SituacaoDaTendencia.Piorando
            : SituacaoDaTendencia.Estavel;
    }

    /// <summary>O mês usa o próprio bloqueio; o acumulado usa o bloqueio até o ponto (<c>baseAcumulada</c>).</summary>
    public static IReadOnlyList<MesDaBase> BaseAcumulada(IEnumerable<MesDaBase> meses, decimal baseInicial, bool bloqueioInicial)
    {
        var acumulada = baseInicial;
        var bloqueado = bloqueioInicial;
        return [.. meses.Select(m =>
        {
            acumulada += m.Base;
            bloqueado |= m.Bloqueado;
            return new MesDaBase(m.Mes, acumulada, bloqueado);
        })];
    }

    /// <summary><c>baseObra</c> na Econômica: medido e reajustes na receita; só as medições na base.</summary>
    public static BaseObra BaseEconomica(IEnumerable<MedicaoNoResultado> medicoes)
    {
        var lista = medicoes.ToList();
        var receita = lista.Sum(m => m.Valor);
        var baseDoPercentual = lista.Where(m => !m.Reajuste).Sum(m => m.Valor);
        return new(receita, receita - baseDoPercentual, baseDoPercentual, []);
    }

    /// <summary><c>baseObra</c> na Financeira, sobre o que já foi filtrado pelos centros e pelo período.</summary>
    public static BaseObra BaseFinanceira(
        IEnumerable<RecebidoNoMes> recebidos,
        IReadOnlyList<EventoDeRecebimento> eventos,
        IReadOnlyList<LiquidoRecebido>? liquidos,
        IReadOnlyList<ConciliacaoDoCentro>? conciliacao)
    {
        var receita = recebidos.Sum(r => r.Valor);

        // O líquido dos reajustes vem do agregado do servidor; somar eventos arredondados criaria percentual falso.
        var reajustes = (liquidos ?? []).Where(a => a.Tipo == "REAJUSTE").ToList();
        var chaves = reajustes.Select(a => (a.Sk, a.Mes)).ToHashSet();
        var semAgregado = eventos.Any(e => e.Tipo == "REAJUSTE" && !e.Bloqueado && !chaves.Contains((e.Sk, e.Mes)));
        var recebido = reajustes.Sum(a => a.Liquido);
        List<string> motivos = [.. eventos.Where(e => e.Bloqueado).Select(e => $"evento {e.Regra ?? "sem regra"} a conferir")];
        if (semAgregado)
        {
            motivos.Add("reajustes recebidos sem líquido agregado (a conferir)");
        }

        if (liquidos is null)
        {
            motivos.Add("payload sem eventos_agg: reajustes recebidos não comprovados (a conferir)");
        }

        if (conciliacao is null)
        {
            motivos.Add("payload sem conciliação: divergências de caixa não comprovadas (a conferir)");
        }

        motivos.AddRange((conciliacao ?? []).Where(c => c.Bloqueada).SelectMany(c => c.Motivos));
        return new(receita, recebido, receita - recebido, [.. motivos.Distinct()]);
    }
}
