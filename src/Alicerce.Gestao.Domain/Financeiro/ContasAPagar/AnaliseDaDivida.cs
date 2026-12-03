using System.Globalization;
using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Empréstimos e financiamentos para um tipo e um credor (porte de frontend/src/paginas/contaspagar/desenho.ts).</summary>
public sealed class AnaliseDaDivida
{
    private readonly ModeloDasContasAPagar _modelo;
    private readonly IReadOnlyList<Titulo> _doTipo;
    private readonly IReadOnlyList<LimiteBancario> _limitesDoTipo;

    public AnaliseDaDivida(ModeloDasContasAPagar modelo, EstadoDaDivida estado)
    {
        _modelo = modelo;
        Estado = estado;
        var tipo = estado.Tipo;
        _doTipo = [.. modelo.Titulos.Where(x => x.Divida && (tipo is null || x.Titulo.Grupo == tipo)).Select(x => x.Titulo)];
        _limitesDoTipo = tipo is null or EstadoDaDivida.SoLimite ? modelo.Dados.Limites : [];
        Titulos = [.. _doTipo.Where(t => DoCredor(t.Fornecedor))];
        Limites = [.. _limitesDoTipo.Where(l => DoCredor(l.Banco))];
        Contratos =
        [
            .. _doTipo.GroupBy(t => (t.Fornecedor, Inicio(t.Historico)))
                .Select(g => EstimativaDeDivida.Contrato([.. g], modelo.Hoje))
                .Where(c => estado.Credor is null || c.Credor == estado.Credor)
                .OrderByDescending(c => c.Saldo),
        ];
        Pago =
        [
            .. modelo.Dados.DividaPaga.Where(p => DoCredor(p.Fornecedor) && tipo != EstadoDaDivida.SoLimite
                && (tipo is null || p.Grupo == tipo)),
        ];
    }

    public EstadoDaDivida Estado { get; }

    /// <summary>Parcelas em aberto do tipo e do credor.</summary>
    public IReadOnlyList<Titulo> Titulos { get; }

    public IReadOnlyList<LimiteBancario> Limites { get; }

    public IReadOnlyList<ContratoDeDivida> Contratos { get; }

    public IReadOnlyList<PagamentoDeDivida> Pago { get; }

    private DateOnly Hoje => _modelo.Hoje;

    private DateOnly MesCorrente => new(Hoje.Year, Hoje.Month, 1);

    public decimal Emprestimos => Titulos.Where(t => t.Grupo == GruposDeTitulo.Emprestimos).Sum(t => t.Valor);

    public decimal Financiamentos => Titulos.Where(t => t.Grupo == GruposDeTitulo.Financiamentos).Sum(t => t.Valor);

    public decimal LimiteUsado => Limites.Sum(l => l.Usado);

    public decimal LimiteTotal => Limites.Sum(l => l.Limite);

    public int Estimados => Contratos.Count(Estimado);

    /// <summary>Saldo devedor estimado; contrato sem estimativa entra pelas parcelas que faltam.</summary>
    public decimal SaldoDevedor => Contratos.Sum(c => Estimado(c) ? c.SaldoDevedor!.Value : c.Saldo);

    public decimal CapitalDeGiro => Contratos.Where(c => c.Giro).Sum(c => c.SaldoOuParcelas);

    public decimal Equipamentos => Contratos.Where(c => !c.Giro).Sum(c => c.SaldoOuParcelas);

    /// <summary>Taxa ao mês ponderada pelo saldo devedor dos contratos estimados.</summary>
    public double TaxaMedia
    {
        get
        {
            var estimados = Contratos.Where(Estimado).ToList();
            var saldo = estimados.Sum(c => (double)c.SaldoDevedor!.Value);
            return estimados.Sum(c => c.Taxa!.Value * (double)c.SaldoDevedor!.Value) / (saldo == 0 ? 1 : saldo);
        }
    }

    /// <summary>Pagas nos 12 meses fechados.</summary>
    public decimal Pagas12Meses =>
        Pago.Where(p => p.Mes >= MesCorrente.AddMonths(-12) && p.Mes < MesCorrente).Sum(p => p.Valor);

    public decimal Proximas12Meses =>
        Titulos.Where(t => t.Vencimento >= Hoje && t.Vencimento < Hoje.AddDays(365)).Sum(t => t.Valor);

    public IReadOnlyList<Titulo> Vencidas => [.. Titulos.Where(t => t.Vencimento < Hoje)];

    /// <summary>12 meses pagos e do mês corrente até a última parcela lançada.</summary>
    public IReadOnlyList<MesDeParcelas> Meses()
    {
        var corrente = MesCorrente;
        var ultima = Titulos.Select(t => PrimeiroDia(t.Vencimento)).Append(corrente).Max();
        var meses = new List<MesDeParcelas>();
        for (var mes = corrente.AddMonths(-12); mes <= ultima; mes = mes.AddMonths(1))
        {
            var pagos = Pago.Where(p => p.Mes == mes).ToList();
            var aPagar = Titulos.Where(t => (t.Vencimento < Hoje ? corrente : PrimeiroDia(t.Vencimento)) == mes).ToList();
            meses.Add(new(
                mes,
                pagos.Where(p => p.Grupo != GruposDeTitulo.Financiamentos).Sum(p => p.Valor),
                pagos.Where(p => p.Grupo == GruposDeTitulo.Financiamentos).Sum(p => p.Valor),
                aPagar.Where(t => t.Grupo != GruposDeTitulo.Financiamentos).Sum(t => t.Valor),
                aPagar.Where(t => t.Grupo == GruposDeTitulo.Financiamentos).Sum(t => t.Valor),
                aPagar.Where(t => t.Vencimento < Hoje).Sum(t => t.Valor)));
        }

        return meses;
    }

    /// <summary>Os três maiores meses (a partir de R$ 100 mil) em que a parcela mensal cai.</summary>
    public IReadOnlyList<AlivioDeParcela> Alivios(IReadOnlyList<MesDeParcelas> meses) =>
    [
        .. Contratos.GroupBy(c => PrimeiroDia(c.Fim).AddMonths(1))
            .Select(g => new AlivioDeParcela(
                g.Key, g.Sum(c => c.Parcela),
                [.. g.Select(c => (c.Credor + " " + (c.Contratado is { } pv and not 0 ? Moeda.Compacto(pv) : string.Empty)).Trim())]))
            .Where(a => a.Valor >= 100_000 && meses.Any(m => m.Mes == a.Mes))
            .OrderByDescending(a => a.Valor)
            .Take(3),
    ];

    /// <summary>Com quem devemos: parcelas que faltam e limite usado. O credor escolhido não recorta a lista.</summary>
    public IReadOnlyList<CredorDaDivida> Credores() =>
    [
        .. _doTipo.Select(t => new CredorDaDivida(
                EstimativaDeDivida.Credor(t.Fornecedor),
                t.Grupo == GruposDeTitulo.Financiamentos ? 0 : t.Valor,
                t.Grupo == GruposDeTitulo.Financiamentos ? t.Valor : 0, 0))
            .Concat(_limitesDoTipo.Where(l => l.Usado != 0)
                .Select(l => new CredorDaDivida(EstimativaDeDivida.Credor(l.Banco), 0, 0, l.Usado)))
            .GroupBy(c => c.Credor, StringComparer.Ordinal)
            .Select(g => new CredorDaDivida(
                g.Key, g.Sum(c => c.Emprestimos), g.Sum(c => c.Financiamentos), g.Sum(c => c.Limite)))
            .OrderByDescending(c => c.Total),
    ];

    public IReadOnlyList<ContratoDeDivida> ComJuros() =>
        [.. Contratos.Where(c => c.Juros is { } j && j != 0).OrderByDescending(c => c.Juros)];

    public IReadOnlyList<ContratoDeDivida> Tabela()
    {
        var ordem = Estado.Ordem;
        return
        [
            .. Contratos.Order(Comparer<ContratoDeDivida>.Create((a, b) =>
            {
                var va = Campo(a, ordem.Coluna);
                var vb = Campo(b, ordem.Coluna);
                // Sem valor fica sempre no fim, em qualquer sentido.
                if (va is null || vb is null)
                {
                    return Ordenacao.Comparar(va, vb);
                }

                var pela = Ordenacao.Comparar(va, vb) * ordem.Sentido;
                return pela != 0 ? pela : b.Saldo.CompareTo(a.Saldo);
            })),
        ];
    }

    /// <summary>Histórico sem o "REF." do começo.</summary>
    public static string Descricao(ContratoDeDivida contrato)
    {
        var h = contrato.Historico;
        if (!h.StartsWith("REF", StringComparison.OrdinalIgnoreCase))
        {
            return h;
        }

        h = h[3..];
        return (h.StartsWith('.') ? h[1..] : h).TrimStart();
    }

    private static object? Campo(ContratoDeDivida c, string coluna) => coluna switch
    {
        "cred" => c.Credor,
        "h" => Descricao(c),
        "tipo" => c.Tipo,
        "parcela" => c.Proxima.Valor,
        "pagas" => c.TotalDeParcelas is { } n ? (decimal)c.Pagas!.Value / n : null,
        "taxa" => c.Taxa is { } i ? (decimal)i : null,
        "sd" => c.SaldoDevedor,
        "saldo" => c.Saldo,
        "prox" => c.Proxima.Vencimento.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture),
        _ => null,
    };

    private static bool Estimado(ContratoDeDivida c) => c.SaldoDevedor is { } sd && sd != 0;

    private static DateOnly PrimeiroDia(DateOnly data) => new(data.Year, data.Month, 1);

    private static string Inicio(string historico) => historico.Length <= 70 ? historico : historico[..70];

    private bool DoCredor(string fornecedor) => Estado.Credor is null || EstimativaDeDivida.Credor(fornecedor) == Estado.Credor;
}
