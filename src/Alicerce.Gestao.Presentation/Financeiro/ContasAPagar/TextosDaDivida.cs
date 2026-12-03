using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Os textos de Empréstimos e financiamentos, iguais aos da web.</summary>
public sealed class TextosDaDivida(ModeloDasContasAPagar modelo, AnaliseDaDivida analise)
{
    private static string Comp(decimal valor) => Moeda.Compacto(valor);

    private EstadoDaDivida Estado => analise.Estado;

    private decimal EmParcelas => analise.Emprestimos + analise.Financiamentos;

    private bool LimiteNoFim => analise.LimiteTotal != 0 && analise.LimiteUsado / analise.LimiteTotal > 0.9m;

    public string Manchete => analise.LimiteTotal == 0
        ? $"{Comp(EmParcelas)} em parcelas"
        : $"{Comp(EmParcelas)} em parcelas · limite {Texto.Porcento(analise.LimiteUsado / analise.LimiteTotal)} tomado";

    public string DetalheDaManchete =>
        $"Parcelas a pagar {Texto.Reais(EmParcelas)} + limite usado {Texto.Reais(analise.LimiteUsado)} · "
        + $"folga no limite {Texto.Reais(analise.LimiteTotal - analise.LimiteUsado)}";

    public IndicadorViewModel DividaTotal() => new(
        "Dívida total (estimada)" + (Estado.Credor is null ? string.Empty : " · " + Estado.Credor),
        Comp(analise.SaldoDevedor + analise.LimiteUsado),
        $"giro {Comp(analise.CapitalDeGiro)} · equipamento {Comp(analise.Equipamentos)} · limite {Comp(analise.LimiteUsado)}",
        Tom.Normal,
        new("Dívida total (estimada)",
            [
                new("Capital de giro (saldo devedor est.)", Texto.Reais(analise.CapitalDeGiro), CoresDasContasAPagar.Emprestimo),
                new("Equipamentos (saldo devedor est.)", Texto.Reais(analise.Equipamentos), CoresDasContasAPagar.Financiamento),
                new("Limite usado", Texto.Reais(analise.LimiteUsado), CoresDasContasAPagar.Limite),
            ],
            $"Saldo devedor estimado {Texto.Reais(analise.SaldoDevedor)} + limite usado {Texto.Reais(analise.LimiteUsado)}. "
            + $"Em parcelas (com juros futuros) são {Texto.Reais(EmParcelas)}. Capital de giro/FGI é a dívida mais cara."));

    public IndicadorViewModel LimiteBancario()
    {
        var limites = analise.Limites;
        var contexto = limites.Count > 0
            ? $"folga {Comp(analise.LimiteTotal - analise.LimiteUsado)} · saldo lançado em {Escrita.Dia(limites[0].Data)}"
            : Estado.Tipo is not null && Estado.Tipo != EstadoDaDivida.SoLimite
                ? "fora deste filtro (escolha Tudo ou Limite bancário)"
                : "sem limite lançado";
        return new(
            "Limite bancário usado", $"{Comp(analise.LimiteUsado)} de {Comp(analise.LimiteTotal)}", contexto,
            LimiteNoFim ? Tom.Aviso : Tom.Normal,
            limites.Count == 0 ? null : new("Cheque especial e conta garantida",
                [.. limites.Select(l => new LinhaDeDetalhe($"{l.Banco} · {l.Empresa}", $"{Comp(l.Usado)} de {Comp(l.Limite)}"))]));
    }

    public IReadOnlyList<IndicadorViewModel> DemaisIndicadores()
    {
        var proximas = analise.Proximas12Meses;
        var pagas = analise.Pagas12Meses;
        decimal? variacao = pagas != 0 ? (proximas / pagas) - 1 : null;
        var estimados = analise.Estimados;
        var taxa = analise.TaxaMedia;
        var recebido = modelo.Dados.Recebido12Meses;
        var vencidas = analise.Vencidas;
        static string DeCem(decimal razao) => Math.Floor((razao * 100) + 0.5m).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        return
        [
            new("Parcelas nos próximos 12 meses", Comp(proximas),
                $"{Comp(proximas / 12)}/mês · "
                    + (variacao is { } v ? (v >= 0 ? "+" : string.Empty) + Texto.Porcento(v) + " vs " : string.Empty)
                    + $"{Comp(pagas)} pagos nos 12 meses anteriores",
                Tom.Normal, null),
            new("Custo médio implícito", estimados > 0 ? Escrita.Ate(taxa * 100, 2) + "% a.m." : "—",
                estimados > 0
                    ? $"≈ {Escrita.Ate((Math.Pow(1 + taxa, 12) - 1) * 100, 1)}% a.a. · estimado em {estimados} de {analise.Contratos.Count} contratos"
                    : "sem dados no histórico",
                Tom.Normal, null),
            new("Da entrada, quanto vai para parcelas",
                recebido != 0 ? $"R$ {DeCem(pagas / recebido)} de cada R$ 100" : "—",
                recebido != 0
                    ? $"12 meses: {Comp(pagas)} de {Comp(recebido)} que entraram · próximos 12 ≈ R$ {DeCem(proximas / recebido)} de cada R$ 100"
                    : "sem recebimentos no período",
                recebido != 0 && proximas / recebido > 0.2m ? Tom.Aviso : Tom.Normal,
                new("Quanto do que entrou foi para parcelas", [],
                    "Quanto do que entrou no caixa nos 12 meses fechados foi para parcelas de empréstimos e financiamentos."
                    + (vencidas.Count > 0
                        ? $" Há {vencidas.Count} parcelas vencidas sem baixa ({Texto.Reais(vencidas.Sum(t => t.Valor))})."
                        : string.Empty))),
        ];
    }

    public string TituloDasParcelas(IReadOnlyList<MesDeParcelas> meses)
    {
        var corrente = new DateOnly(modelo.Hoje.Year, modelo.Hoje.Month, 1);
        var pagas = meses.Where(m => m.Mes < corrente).Sum(m => m.EmprestimosPagos + m.FinanciamentosPagos);
        return $"Parcelas por mês · próximos 12 meses: {Comp(analise.Proximas12Meses / 12)}/mês · 12 anteriores: {Comp(pagas / 12)}/mês pagos";
    }

    public static Detalhe DetalheDoMes(MesDeParcelas mes)
    {
        (string Nome, decimal Valor, string Cor)[] partes =
        [
            ("Empréstimos pagos", mes.EmprestimosPagos, CoresDasContasAPagar.Emprestimo),
            ("Financiamentos pagos", mes.FinanciamentosPagos, CoresDasContasAPagar.Financiamento),
            ("Empréstimos a pagar", mes.EmprestimosAPagar, CoresDasContasAPagar.EmprestimoAPagar),
            ("Financiamentos a pagar", mes.FinanciamentosAPagar, CoresDasContasAPagar.FinanciamentoAPagar),
        ];
        var linhas = partes.Where(p => p.Valor != 0).Select(p => new LinhaDeDetalhe(p.Nome, Texto.Reais(p.Valor), p.Cor)).ToList();
        linhas.Add(new("Total", Texto.Reais(mes.Total)));
        return new(Texto.Mes(mes.Mes), linhas,
            mes.Vencidas != 0 ? $"Inclui {Texto.Reais(mes.Vencidas)} de parcelas vencidas sem baixa." : null);
    }

    public static string Alivio(AlivioDeParcela alivio) =>
        $"▼ {Texto.Mes(alivio.Mes)}: a parcela mensal cai {Comp(alivio.Valor)}. Terminam: {string.Join(", ", alivio.Contratos)}";

    public static Detalhe DetalheDoCredor(CredorDaDivida credor, decimal total)
    {
        (string Nome, decimal Valor, string Cor)[] partes =
        [
            ("Empréstimos (parcelas)", credor.Emprestimos, CoresDasContasAPagar.Emprestimo),
            ("Financiamentos (parcelas)", credor.Financiamentos, CoresDasContasAPagar.Financiamento),
            ("Limite usado", credor.Limite, CoresDasContasAPagar.Limite),
        ];
        var linhas = partes.Where(p => p.Valor != 0).Select(p => new LinhaDeDetalhe(p.Nome, Texto.Reais(p.Valor), p.Cor)).ToList();
        linhas.Add(new("Total", Texto.Reais(credor.Total)));
        return new($"{credor.Credor} · {Texto.Porcento(credor.Total / total)} do total", linhas);
    }

    public string ResumoDosJuros
    {
        get
        {
            var juros = analise.ComJuros();
            var total = juros.Sum(c => c.Juros!.Value);
            return total != 0
                ? $"≈ {Comp(total)}/mês · capital de giro = {Texto.Porcento(juros.Where(c => c.Giro).Sum(c => c.Juros!.Value) / total)} dos juros"
                : "sem taxa no histórico dos contratos";
        }
    }

    public static string NomeNosJuros(ContratoDeDivida c) =>
        $"{c.Credor} · {(c.Giro ? "giro" : "equip.")} {(c.Contratado is { } pv && pv != 0 ? Comp(pv) : string.Empty)}".TrimEnd();

    public static string TaxaCurta(ContratoDeDivida c) => Escrita.Ate(c.Taxa!.Value * 100, 1) + "%";

    public static Detalhe DetalheDosJuros(ContratoDeDivida c) => new(
        c.Credor + " · " + (c.Giro ? "capital de giro" : "equipamento"),
        [
            new("Juros do mês (est.)", Texto.Reais(c.Juros!.Value)),
            new("Taxa implícita", Escrita.Ate(c.Taxa!.Value * 100, 2) + "% a.m."),
            new("Saldo devedor (est.)", Texto.Reais(c.SaldoDevedor!.Value)),
            new("Termina", Texto.Mes(c.Fim)),
        ],
        c.Historico);

    public int SemJuros => analise.Contratos.Count - analise.ComJuros().Count;

    public string TituloDosContratos =>
        $"Contratos{(Estado.Credor is null ? string.Empty : " · " + Estado.Credor)} · {analise.Contratos.Count} em aberto"
        + (analise.Limites.Any(l => l.Limite != 0) ? " + limite bancário (última linha)" : string.Empty);

    /// <summary>No ERP o contrato está com o outro tipo.</summary>
    private static string? TipoNoErp(ContratoDeDivida c)
    {
        var nome = c.GrupoNoErp switch
        {
            GruposDeTitulo.Emprestimos => "Empréstimo",
            GruposDeTitulo.Financiamentos => "Financiamento",
            _ => null,
        };
        return nome is not null && nome != c.Tipo ? nome.ToLowerInvariant() : null;
    }

    public static string OrigemDoTipo(ContratoDeDivida c) =>
        (c.Credito is { } cr
            ? $"Entrou {Texto.Reais(cr.Valor)} no caixa em {Escrita.DiaComAno(cr.Data)}"
            : "Não houve crédito no caixa: financiamento")
        + (TipoNoErp(c) is { } erp ? " · no ERP está como " + erp : string.Empty);

    public static ItemDeContrato Linha(ContratoDeDivida c) => new(
        c.Credor,
        AnaliseDaDivida.Descricao(c),
        c.Tipo + (TipoNoErp(c) is null ? string.Empty : " *"),
        Texto.Reais(c.Proxima.Valor),
        c.TotalDeParcelas is { } n ? $"{c.Pagas}/{n}" : "—",
        c.Taxa is { } i ? Escrita.Ate(i * 100, 2) + "%" : "—",
        c.SaldoDevedor is { } sd && sd != 0 ? Texto.Reais(sd) : "—",
        Texto.Reais(c.Saldo) + (c.Vencidas > 0 ? $" ({c.Vencidas} venc.)" : string.Empty),
        $"{Escrita.DiaComAno(c.Proxima.Vencimento)} → {Texto.Mes(c.Fim)}")
    {
        ComVencidas = c.Vencidas > 0,
    };

    /// <summary>A última linha da tabela: o limite bancário.</summary>
    public ItemDeContrato? LinhaDoLimite()
    {
        var limites = analise.Limites.Where(l => l.Limite != 0).ToList();
        if (limites.Count == 0)
        {
            return null;
        }

        var usado = limites.Sum(l => l.Usado);
        var total = limites.Sum(l => l.Limite);
        return new(
            Estado.Credor ?? "Bancos",
            $"Cheque especial / conta garantida · {limites.Count} conta{(limites.Count > 1 ? "s" : string.Empty)}",
            "Limite", "—", "—", "—", Texto.Reais(usado),
            $"{Texto.Porcento(total != 0 ? usado / total : 0)} de {Comp(total)}", "à vista")
        {
            EhLimite = true,
            LimiteNoFim = total != 0 && usado / total > 0.9m,
        };
    }
}
