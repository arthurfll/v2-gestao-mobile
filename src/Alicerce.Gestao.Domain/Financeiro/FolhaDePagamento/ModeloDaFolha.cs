namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>
/// Agregações que não dependem dos filtros (porte de frontend/src/paginas/folha/desenho.ts). Mês é o primeiro
/// dia dele.
/// </summary>
public sealed class ModeloDaFolha
{
    private static readonly DateOnly Inicio = new(2025, 1, 1);

    private readonly Dictionary<(DateOnly, string, string), decimal> _porLocal = [];
    private readonly Dictionary<DateOnly, decimal> _medido = [];
    private readonly Dictionary<(string, DateOnly), decimal> _medidoDoContrato = [];
    private readonly Dictionary<(DateOnly Mes, string Grupo, string Categoria), decimal> _porGrupo = [];
    private readonly Dictionary<string, string> _localDoGrupo = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _contratoDoCentro = new(StringComparer.Ordinal);

    public ModeloDaFolha(DadosDaFolha dados)
    {
        Dados = dados;
        MesAtual = new DateOnly(dados.Hoje.Year, dados.Hoje.Month, 1);
        var meses = new List<DateOnly>();
        for (var m = Inicio; m <= MesAtual; m = m.AddMonths(1))
        {
            meses.Add(m);
        }

        Meses = meses;
        Fechados = [.. meses.Where(m => m < MesAtual)];
        Ultimos12 = [.. Fechados.TakeLast(12)];
        Anos = [.. Fechados.Select(m => m.Year).Distinct().OrderDescending()];

        foreach (var v in dados.Mensal)
        {
            Acumular(_porLocal, (v.Mes, v.Local, v.Categoria), v.Valor);
        }

        foreach (var m in dados.Medido)
        {
            Acumular(_medido, m.Mes, m.Valor);
            Acumular(_medidoDoContrato, (m.Contrato, m.Mes), m.Valor);
        }

        // Mês com salário de obra faltando (ex.: mar/25): não entra em comparações.
        var ordenados = Fechados.Select(m => Total(m, Categorias.SalarioDeObra)).Order().ToList();
        var mediana = ordenados.Count == 0 ? 0 : ordenados[ordenados.Count / 2];
        SemSalario = Fechados.Where(m => Total(m, Categorias.SalarioDeObra) < mediana * 0.4m).ToHashSet();

        AgruparPorObra();
        Grupos = [.. _localDoGrupo.Keys.Order(StringComparer.Ordinal)];
    }

    public DadosDaFolha Dados { get; }

    public DateOnly MesAtual { get; }

    public IReadOnlyList<DateOnly> Meses { get; }

    public IReadOnlyList<DateOnly> Fechados { get; }

    public IReadOnlyList<DateOnly> Ultimos12 { get; }

    public IReadOnlyList<int> Anos { get; }

    public IReadOnlySet<DateOnly> SemSalario { get; }

    /// <summary>Obras (contrato; um contrato pode ter vários centros) e escritório.</summary>
    public IReadOnlyList<string> Grupos { get; }

    public static decimal Soma(IEnumerable<DateOnly> meses, Func<DateOnly, decimal> valor) => meses.Sum(valor);

    public static decimal Media(IReadOnlyCollection<DateOnly> meses, Func<DateOnly, decimal> valor) =>
        meses.Sum(valor) / Math.Max(meses.Count, 1);

    public static decimal Razao(decimal parte, decimal todo) => parte / OuUm(todo);

    public decimal Sobre(IReadOnlyCollection<DateOnly> meses, Func<DateOnly, decimal> valor, Func<DateOnly, decimal>? sobre = null) =>
        Razao(meses.Sum(valor), meses.Sum(sobre ?? Medido));

    public decimal NoLocal(DateOnly mes, string local, string categoria) => _porLocal.GetValueOrDefault((mes, local, categoria));

    public decimal Total(DateOnly mes, string categoria) => Categorias.Locais.Sum(l => NoLocal(mes, l, categoria));

    public decimal Medido(DateOnly mes) => _medido.GetValueOrDefault(mes);

    public decimal MedidoDoGrupo(string grupo, DateOnly mes) => _medidoDoContrato.GetValueOrDefault((grupo, mes));

    public decimal DoGrupo(DateOnly mes, string grupo, string categoria) => _porGrupo.GetValueOrDefault((mes, grupo, categoria));

    public string LocalDoGrupo(string grupo) => _localDoGrupo[grupo];

    public string GrupoDoCentro(string centro) => Categorias.CentroDoEscritorio(centro) ? Categorias.GrupoEscritorio
        : _contratoDoCentro.GetValueOrDefault(centro) is { Length: > 0 } contrato ? contrato : centro;

    public decimal Salario(DateOnly mes) => Categorias.Salarios.Sum(c => Total(mes, c));

    /// <summary>
    /// Encargos: o que foi lançado na Matriz acima da parte do escritório (proporcional ao salário dele) vai para
    /// as outras áreas, proporcional ao salário de cada uma (pedido do especialista em folha, 08/10/2026).
    /// </summary>
    public decimal Rateado(DateOnly mes, string local, string categoria)
    {
        var valor = NoLocal(mes, local, categoria);
        if (categoria is not (Categorias.Inss or Categorias.Fgts))
        {
            return valor;
        }

        var excedente = Excedente(mes, categoria);
        return local == Categorias.LocalEscritorio
            ? valor - excedente
            : valor + (excedente * SalarioNoLocal(mes, local)
                / OuUm(Salario(mes) - SalarioNoLocal(mes, Categorias.LocalEscritorio)));
    }

    public decimal InssDoEscritorio(DateOnly mes) =>
        Total(mes, Categorias.Inss) * NoLocal(mes, Categorias.LocalEscritorio, Categorias.SalarioDoEscritorio) / OuUm(Salario(mes));

    public decimal Escritorio(DateOnly mes) =>
        Categorias.DoEscritorio.Sum(c => NoLocal(mes, Categorias.LocalEscritorio, c)) + InssDoEscritorio(mes);

    public decimal EscritorioGastoUnico(DateOnly mes) =>
        NoLocal(mes, Categorias.LocalEscritorio, Categorias.Plr) + NoLocal(mes, Categorias.LocalEscritorio, Categorias.GastoUnico);

    public decimal Equipamentos(DateOnly mes) => NoLocal(mes, Categorias.LocalEquipamentos, Categorias.Equipamentos);

    public decimal Estrutura(DateOnly mes) => Escritorio(mes) + Equipamentos(mes);

    /// <summary>Razão em 12 meses móveis; nula enquanto não houver 12 meses fechados.</summary>
    public IReadOnlyList<decimal?> Movel(
        IEnumerable<DateOnly> meses, Func<DateOnly, decimal> valor, Func<DateOnly, decimal>? sobre = null) =>
        [.. meses.Select(mes =>
        {
            if (mes >= MesAtual)
            {
                return (decimal?)null;
            }

            var janela = Fechados.Where(x => x <= mes && x > mes.AddMonths(-12)).ToList();
            return janela.Count == 12 ? Sobre(janela, valor, sobre) : null;
        })];

    private static decimal OuUm(decimal valor) => valor == 0 ? 1 : valor;

    private static void Acumular<TChave>(Dictionary<TChave, decimal> mapa, TChave chave, decimal valor)
        where TChave : notnull => mapa[chave] = mapa.GetValueOrDefault(chave) + valor;

    private decimal SalarioNoLocal(DateOnly mes, string local) => Categorias.Salarios.Sum(c => NoLocal(mes, local, c));

    private decimal Excedente(DateOnly mes, string categoria) => Math.Max(
        0,
        NoLocal(mes, Categorias.LocalEscritorio, categoria)
            - (Total(mes, categoria) * SalarioNoLocal(mes, Categorias.LocalEscritorio) / OuUm(Salario(mes))));

    private void AgruparPorObra()
    {
        foreach (var c in Dados.CentrosDosContratos)
        {
            _contratoDoCentro[c.Centro] = c.Contrato;
        }

        foreach (var v in Dados.PorCentro)
        {
            var grupo = GrupoDoCentro(v.Centro);
            _localDoGrupo.TryAdd(grupo, Categorias.LocalDoCentro(v.Centro));
            Acumular(_porGrupo, (v.Mes, grupo, v.Categoria), v.Valor);
        }

        // O mesmo rateio dos encargos, agora entre as obras.
        foreach (var mes in Dados.PorCentro.Select(v => v.Mes).Distinct().ToList())
        {
            var grupos = Dados.PorCentro.Where(v => v.Mes == mes).Select(v => GrupoDoCentro(v.Centro)).Distinct().ToList();
            var obras = grupos.Where(g => g != Categorias.GrupoEscritorio).ToList();
            decimal SalarioDoGrupo(string g) => Categorias.Salarios.Sum(c => DoGrupo(mes, g, c));
            var total = obras.Sum(SalarioDoGrupo);
            foreach (var categoria in new[] { Categorias.Inss, Categorias.Fgts })
            {
                var excedente = Excedente(mes, categoria);
                if (excedente == 0 || total == 0 || !grupos.Contains(Categorias.GrupoEscritorio))
                {
                    continue;
                }

                Acumular(_porGrupo, (mes, Categorias.GrupoEscritorio, categoria), -excedente);
                foreach (var obra in obras)
                {
                    Acumular(_porGrupo, (mes, obra, categoria), excedente * SalarioDoGrupo(obra) / total);
                }
            }
        }
    }
}
