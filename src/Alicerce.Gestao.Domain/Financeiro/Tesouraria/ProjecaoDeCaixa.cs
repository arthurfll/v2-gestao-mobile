namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>
/// Números de partida e projeção de 13 semanas. Porte de <c>nucleo</c>
/// (frontend/src/paginas/tesouraria/desenho.ts): a API entrega dados agregados e a conta é do cliente.
/// </summary>
public sealed class ProjecaoDeCaixa
{
    public const int Semanas = 13;

    private readonly List<PontoDaCurva> _curva;
    private readonly decimal _totalDaCurva;

    public ProjecaoDeCaixa(DadosDaTesouraria dados)
    {
        Dados = dados;
        var hoje = dados.Hoje;
        Janela = [.. Enumerable.Range(0, Semanas).Select(i => new SemanaDaJanela(hoje.AddDays(7 * i), hoje.AddDays((7 * i) + 6)))];

        var contas = dados.Contas;
        EmConta = contas.Sum(c => c.SaldoEmConta);
        AplicadoLivre = contas.Sum(c => c.AplicadoLivre);
        AplicadoBloqueado = contas.Sum(c => c.AplicadoBloqueado);
        // ajustes manuais do dia NÃO entram (decisão 23/09/2026)
        CaixaDeHoje = EmConta + AplicadoLivre;
        LimiteTotal = contas.Sum(c => c.LimiteTotal);
        LimiteUsado = contas.Sum(c => c.LimiteUtilizado);

        var receber = dados.Receber;
        Protocoladas = receber.Where(r => r.Tipo == ItemAReceber.Medicao && r.Protocolada).Sum(r => r.Valor);
        NaoProtocoladas = receber.Where(r => r.Tipo == ItemAReceber.Medicao && !r.Protocolada).Sum(r => r.Valor);
        Reajustes = receber.Where(r => r.Tipo == ItemAReceber.Reajuste).Sum(r => r.Valor);
        TotalVencido = dados.Vencidos.Sum(v => v.Valor);
        VencidoNoG90 = dados.Vencidos.Where(v => v.Fonte == "G90").Sum(v => v.Valor);

        // base da projeção (auditoria de tesouraria, 25/09/2026)
        Vencidos = [.. dados.Titulos.Where(t => t.Data < hoje).OrderByDescending(t => t.Valor)];
        Futuros = [.. dados.Titulos.Where(t => t.Data >= hoje && SemanaDe(t.Data) < Semanas)];
        Lancado = PorSemana(Futuros);
        // sem parcelas de empréstimo/financiamento
        LancadoSemDivida = PorSemana(Futuros.Where(t => !t.Divida));

        // curva real de recebimento: fração do valor recebida até x dias depois do fim da competência
        _curva = [.. dados.CurvaDeRecebimento.OrderBy(p => p.Dias)];
        var total = _curva.Sum(p => p.Valor);
        _totalDaCurva = total == 0 ? 1 : total;

        Competencias = CompetenciasPorMedir();
        ObrasParaSimular = [.. dados.GastoDasObras.Select(g => g.Obra).Distinct()
            .Select(o => (Obra: o, Valor: dados.GastoDasObras
                .Where(g => g.Obra == o && dados.SaidasPorMes.TakeLast(6).Any(m => m.Mes == g.Mes))
                .Sum(g => g.Valor)))
            .Where(o => o.Valor > 0)
            .OrderByDescending(o => o.Valor)
            .Select(o => o.Obra)];

        var normal = Gasto(6).PorSemana;
        Cobertura = normal != 0 ? Math.Min(1, LancadoSemDivida.Sum() / (normal * Semanas)) : 1;
    }

    public DadosDaTesouraria Dados { get; }

    public IReadOnlyList<SemanaDaJanela> Janela { get; }

    public DateOnly Fim => Janela[Semanas - 1].Ate;

    public decimal EmConta { get; }

    public decimal AplicadoLivre { get; }

    public decimal AplicadoBloqueado { get; }

    public decimal CaixaDeHoje { get; }

    public decimal LimiteTotal { get; }

    public decimal LimiteUsado { get; }

    public decimal LimiteLivre => LimiteTotal - LimiteUsado;

    public decimal PosicaoLiquida => EmConta + AplicadoLivre - LimiteUsado;

    public decimal Protocoladas { get; }

    public decimal NaoProtocoladas { get; }

    public decimal Reajustes { get; }

    public decimal TotalVencido { get; }

    public decimal VencidoNoG90 { get; }

    /// <summary>Títulos vencidos sem baixa, maiores primeiro.</summary>
    public IReadOnlyList<TituloAPagar> Vencidos { get; }

    public IReadOnlyList<TituloAPagar> Futuros { get; }

    public IReadOnlyList<decimal> Lancado { get; }

    public IReadOnlyList<decimal> LancadoSemDivida { get; }

    /// <summary>Competências ainda sem medição que recebem dentro da janela.</summary>
    public IReadOnlyList<DateOnly> Competencias { get; }

    /// <summary>Obras com gasto nos últimos 6 meses, maiores primeiro.</summary>
    public IReadOnlyList<string> ObrasParaSimular { get; }

    /// <summary>Quanto do gasto normal de 13 semanas (sem dívida) já está lançado.</summary>
    public decimal Cobertura { get; }

    public int PontosDaCurva => _curva.Count;

    public decimal DiasMediosDeRecebimento => _curva.Sum(p => p.Dias * p.Valor) / _totalDaCurva;

    public static DateOnly FimDoMes(DateOnly mes) => new(mes.Year, mes.Month, DateTime.DaysInMonth(mes.Year, mes.Month));

    public static int DiasEntre(DateOnly de, DateOnly ate) => ate.DayNumber - de.DayNumber;

    public int Idade(TituloAPagar titulo) => DiasEntre(titulo.Data, Dados.Hoje);

    /// <summary>Gasto médio por semana, SEM dívida (a dívida entra uma vez só, pelo lançado): N meses fechados.</summary>
    public BaseDeGasto Gasto(int meses)
    {
        List<SaidaDoMes> ultimos = [.. Dados.SaidasPorMes.TakeLast(meses)];
        var dias = ultimos.Sum(m => DateTime.DaysInMonth(m.Mes.Year, m.Mes.Month));
        var saidas = ultimos.Sum(m => m.Saidas);
        var divida = ultimos.Sum(m => m.Divida);
        return new(ultimos, dias, saidas, divida, dias != 0 ? (saidas - divida) / dias * 7 : 0);
    }

    public decimal Recebido(int dias) =>
        dias <= 0 ? 0 : _curva.Where(p => p.Dias <= dias).Sum(p => p.Valor) / _totalDaCurva;

    public decimal GastoDaObra(string obra, int meses)
    {
        var gasto = Gasto(meses);
        return gasto.Dias == 0 ? 0 : Dados.GastoDasObras
            .Where(g => g.Obra == obra && gasto.Meses.Any(m => m.Mes == g.Mes))
            .Sum(g => g.Valor) / gasto.Dias * 7;
    }

    public decimal GastoMensalDaObra(string obra, int meses) => GastoDaObra(obra, meses) * 365 / 12 / 7;

    public decimal MedicaoDaObra(string obra, int meses)
    {
        List<MedidoNoMes> ultimos = [.. Dados.Medido.TakeLast(meses)];
        return ultimos.Count == 0 ? 0 : Dados.MedidoDasObras
            .Where(m => m.Obra == obra && ultimos.Any(u => u.Mes == m.Mes))
            .Sum(m => m.Valor) / ultimos.Count;
    }

    /// <summary>Efeito mensal "no regime" (fora da janela): o que a obra mede − o que ela gasta, por mês.</summary>
    public decimal Regime(FimDeObra fim, int meses) =>
        (fim.TiraMedicao ? MedicaoDaObra(fim.Obra, meses) : 0) - GastoMensalDaObra(fim.Obra, meses);

    public static DateOnly CorteDoGasto(FimDeObra fim) => fim.Data.AddDays(fim.DiasDePagamento);

    public IReadOnlyList<TituloAPagar> Atrasados(PagamentoDeAtrasados quais) => quais switch
    {
        PagamentoDeAtrasados.Nenhum => [],
        PagamentoDeAtrasados.MaisDeTrintaDias => [.. Vencidos.Where(t => Idade(t) > 30)],
        _ => Vencidos,
    };

    /// <param name="comEstimativas">Linha do cenário: soma o gasto ainda não lançado e as próximas medições.</param>
    public ProjecaoDasSemanas Projetar(SimulacaoDeCaixa simulacao, bool comEstimativas)
    {
        var premissas = simulacao.Premissas;
        var entradas = new decimal[Semanas];
        var saidas = Dados.PagarSemanas.Select(s => s.Adiavel + s.NaoAdiavel).ToArray();
        var atraso = (int)Math.Floor((simulacao.AtrasoDias / 7m) + 0.5m);

        void Distribuir(decimal valor, int de, int ate)
        {
            for (var w = de; w <= ate; w++)
            {
                if (w + atraso < Semanas)
                {
                    entradas[w + atraso] += valor / (ate - de + 1);
                }
            }
        }

        var antecipado = Protocoladas * simulacao.AnteciparPorcento / 100;
        var custo = antecipado * simulacao.JurosAoMes / 100 * 0.5m;
        Distribuir(Protocoladas - antecipado, 0, 4);
        Distribuir(NaoProtocoladas, 5, 8);
        if (simulacao.Reajustes)
        {
            Distribuir(Reajustes, 9, 12);
        }

        entradas[0] += antecipado - custo;
        if (simulacao.AdiarSemanas != 0)
        {
            for (var w = Semanas - 1; w >= 1; w--)
            {
                var adiavel = Dados.PagarSemanas[w].Adiavel;
                saidas[w] -= adiavel;
                if (w + simulacao.AdiarSemanas < Semanas)
                {
                    saidas[w + simulacao.AdiarSemanas] += adiavel;
                }
            }
        }

        var vencido = Atrasados(premissas.Atrasados).Sum(t => t.Valor);
        var atrasados = Enumerable.Range(0, Semanas).Select(w => w < premissas.Semanas ? vencido / premissas.Semanas : 0).ToArray();
        for (var w = 0; w < Semanas; w++)
        {
            saidas[w] += atrasados[w];
        }

        var gasto = Gasto(premissas.Base).PorSemana;
        IReadOnlyList<FimDeObra> fins = comEstimativas ? simulacao.Fins : [];
        decimal[] gastoQueSai = [.. Janela.Select(s => fins.Sum(f => GastoDaObra(f.Obra, premissas.Base) * Depois(s.De, s.Ate, CorteDoGasto(f))))];
        var lancadoPorObra = fins.Select(f => LancadoDaObra(f.Obra)).ToList();
        decimal[] lancadoQueSai = [.. Janela.Select((s, w) => fins.Select((f, i) => lancadoPorObra[i][w] * Depois(s.De, s.Ate, CorteDoGasto(f))).Sum())];
        // custo único de desmobilização na semana do término
        decimal[] desmobilizacao = [.. Janela.Select(s => fins.Where(f => f.Data >= s.De && f.Data <= s.Ate).Sum(f => f.Desmobilizacao))];
        decimal MedicaoPerdida(DateOnly competencia) => fins.Where(f => f.TiraMedicao)
            .Sum(f => MedicaoDaObra(f.Obra, premissas.Base) * Depois(competencia, FimDoMes(competencia), f.Data));

        var porMes = premissas.Medicao * 1_000_000;
        var novas = NovasPorSemana(c => Math.Max(0, porMes - MedicaoPerdida(c)));
        var semFim = NovasPorSemana(_ => porMes);
        decimal[] gastoEstimado = [.. Enumerable.Range(0, Semanas).Select(w => comEstimativas
            ? Math.Max(0, gasto - gastoQueSai[w] - (LancadoSemDivida[w] - lancadoQueSai[w])) + desmobilizacao[w]
            : 0)];
        decimal[] medicaoEstimada = [.. Enumerable.Range(0, Semanas).Select(w => comEstimativas && w - atraso >= 0 ? novas[w - atraso] : 0)];
        decimal[] medicaoQueSai = [.. Enumerable.Range(0, Semanas).Select(w => comEstimativas && w - atraso >= 0 ? semFim[w - atraso] - novas[w - atraso] : 0)];

        var acumulado = CaixaDeHoje;
        var saldo = new decimal[Semanas];
        for (var w = 0; w < Semanas; w++)
        {
            acumulado += entradas[w] + medicaoEstimada[w] - saidas[w] - gastoEstimado[w];
            saldo[w] = acumulado;
        }

        var menor = saldo.Min();
        return new(
            entradas, saidas, gastoEstimado, medicaoEstimada, atrasados, saldo, menor, Array.IndexOf(saldo, menor),
            vencido, gasto, gastoQueSai, medicaoQueSai, lancadoQueSai, desmobilizacao);
    }

    private int SemanaDe(DateOnly data) => (int)Math.Floor(DiasEntre(Dados.Hoje, data) / 7m);

    private decimal[] PorSemana(IEnumerable<TituloAPagar> titulos)
    {
        var porSemana = new decimal[Semanas];
        foreach (var titulo in titulos)
        {
            porSemana[SemanaDe(titulo.Data)] += titulo.Valor;
        }

        return porSemana;
    }

    // contas já lançadas da obra (sem empréstimo), por semana: depois do corte saem do "já lançado" junto com o gasto da obra
    private decimal[] LancadoDaObra(string obra) => PorSemana(Futuros.Where(
        t => !t.Divida && Dados.CentroContrato.TryGetValue(t.Obra, out var contrato) && contrato == obra));

    // fração do período depois do término (0 = ainda trabalhando, 1 = já terminou)
    private static decimal Depois(DateOnly de, DateOnly ate, DateOnly fim) =>
        fim < de ? 1 : fim >= ate ? 0 : (decimal)DiasEntre(fim, ate) / (DiasEntre(de, ate) + 1);

    private List<DateOnly> CompetenciasPorMedir()
    {
        var ultima = Dados.Medido.Count > 0 ? Dados.Medido[^1].Mes : new DateOnly(Dados.Hoje.Year, Dados.Hoje.Month, 1);
        var competencias = new List<DateOnly>();
        for (var mes = ultima.AddMonths(1); FimDoMes(mes) < Fim; mes = mes.AddMonths(1))
        {
            competencias.Add(mes);
        }

        return competencias;
    }

    private decimal[] NovasPorSemana(Func<DateOnly, decimal> medicao) =>
        [.. Janela.Select(s => Competencias.Sum(c =>
            medicao(c) * (Recebido(DiasEntre(FimDoMes(c), s.Ate) + 1) - Recebido(DiasEntre(FimDoMes(c), s.De)))))];
}
