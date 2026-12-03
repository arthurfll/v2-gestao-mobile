using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Quanto se pagou a um beneficiário. Olha todos os pagamentos a ele, sem os filtros da tela.</summary>
public sealed class FichaDoBeneficiario
{
    private const int MaioresPartes = 6;
    private const int LancamentosNaFicha = 200;

    public FichaDoBeneficiario(ModeloDoFluxo modelo, string chave, Intervalo periodo)
    {
        Chave = chave;
        Nome = modelo.Nome(chave);
        Periodo = periodo;
        Anterior = AnaliseDoFluxo.AntesDe(periodo);
        var todos = modelo.Dados.Saidas.Where(s => s.Beneficiario == chave).ToList();
        var noPeriodo = todos.Where(s => periodo.Contem(s.Data)).ToList();
        Cadastro = modelo.Dados.Beneficiarios.GetValueOrDefault(chave);
        Tipo = todos.Count > 0 ? todos[0].Tipo : string.Empty;
        Pago = noPeriodo.Sum(s => s.Valor);
        PagoAntes = Anterior is { } a ? todos.Where(s => a.Contem(s.Data)).Sum(s => s.Valor) : null;
        Desde = todos.Sum(s => s.Valor);
        Pagamentos = todos.Count;
        PagamentosNoPeriodo = noPeriodo.Count;
        Ultimo = todos.Count > 0 ? todos.Max(s => s.Data) : null;
        var porMes = todos.ToLookup(s => new DateOnly(s.Data.Year, s.Data.Month, 1));
        Meses = [.. modelo.Meses().Select(m => (m, porMes[m].Sum(s => s.Valor)))];
        PorObra = Maiores(noPeriodo, s => Texto.Apelido(s.Obra));
        PorTipo = Maiores(noPeriodo, s => s.Subgrupo.Length > 0 ? s.Subgrupo : s.Grupo);
        Lancamentos = [.. noPeriodo.OrderByDescending(s => s.Data).Take(LancamentosNaFicha)];
    }

    public string Chave { get; }

    public string Nome { get; }

    public Beneficiario? Cadastro { get; }

    public string Tipo { get; }

    public Intervalo Periodo { get; }

    public Intervalo? Anterior { get; }

    public decimal Pago { get; }

    public decimal? PagoAntes { get; }

    /// <summary>Pago desde jan/25.</summary>
    public decimal Desde { get; }

    public int Pagamentos { get; }

    public int PagamentosNoPeriodo { get; }

    public decimal TicketMedio => PagamentosNoPeriodo > 0 ? Pago / PagamentosNoPeriodo : 0;

    public DateOnly? Ultimo { get; }

    public IReadOnlyList<(DateOnly Mes, decimal Valor)> Meses { get; }

    public IReadOnlyList<ParteDoPago> PorObra { get; }

    public IReadOnlyList<ParteDoPago> PorTipo { get; }

    public IReadOnlyList<Saida> Lancamentos { get; }

    private static List<ParteDoPago> Maiores(IEnumerable<Saida> saidas, Func<Saida, string> chave) =>
    [
        .. saidas.GroupBy(chave, StringComparer.Ordinal).Select(g => new ParteDoPago(g.Key, g.Sum(s => s.Valor)))
            .OrderByDescending(p => p.Valor).Take(MaioresPartes),
    ];
}
