using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>O que a tela mostra para um filtro (porte de frontend/src/paginas/folha/desenho.ts).</summary>
public sealed partial class AnaliseDaFolha
{
    private readonly ModeloDaFolha _m;

    public AnaliseDaFolha(ModeloDaFolha modelo, FiltroDaFolha filtro)
    {
        _m = modelo;
        Periodo = filtro.Ano is { } ano ? [.. modelo.Fechados.Where(m => m.Year == ano)] : modelo.Ultimos12;
        Visiveis = filtro.Ano is { } a
            ? [.. modelo.Meses.Where(m => m.Year == a)]
            : [.. modelo.Ultimos12, modelo.MesAtual];
        Anteriores = [.. Periodo.Select(m => m.AddMonths(-12))
            .Where(m => m >= modelo.Meses[0] && !modelo.SemSalario.Contains(m))];
        Obras = [.. modelo.Grupos.Where(g => (filtro.Local is null || modelo.LocalDoGrupo(g) == filtro.Local)
            && Periodo.Sum(m => Categorias.Folha.Sum(c => modelo.DoGrupo(m, g, c))) > 0)];
        // Obra que saiu das opções deixa de filtrar.
        Filtro = filtro.Obra is not null && !Obras.Contains(filtro.Obra) ? filtro with { Obra = null } : filtro;
        Series = Filtro.Tipo is null ? Serie.Todas : [.. Serie.Todas.Where(s => s.Chave == Filtro.Tipo)];
    }

    public FiltroDaFolha Filtro { get; }

    /// <summary>Meses fechados do período, base dos cartões.</summary>
    public IReadOnlyList<DateOnly> Periodo { get; }

    /// <summary>Meses no gráfico, com o parcial.</summary>
    public IReadOnlyList<DateOnly> Visiveis { get; }

    /// <summary>Os mesmos meses um ano antes, sem os que não servem de comparação.</summary>
    public IReadOnlyList<DateOnly> Anteriores { get; }

    public IReadOnlyList<string> Obras { get; }

    public IReadOnlyList<Serie> Series { get; }

    private IReadOnlyList<string> CategoriasDoTipo => Filtro.Tipo is null ? Categorias.Folha : Series[0].Categorias;

    public decimal DaSerie(DateOnly mes, Serie serie) => Filtro.Obra is { } obra
        ? serie.Categorias.Sum(c => _m.DoGrupo(mes, obra, c))
        : serie.Categorias.Sum(c => (Filtro.Local is null ? Categorias.Locais : [Filtro.Local]).Sum(l => _m.Rateado(mes, l, c)));

    public decimal Selecionado(DateOnly mes) => Series.Sum(s => DaSerie(mes, s));

    public decimal MedidoSelecionado(DateOnly mes) => Filtro.Obra is { } obra ? _m.MedidoDoGrupo(obra, mes) : _m.Medido(mes);

    public ComparacaoDoPeriodo Comparar()
    {
        var comparaveis = Periodo.Where(m => !_m.SemSalario.Contains(m)).ToList();
        var temAnterior = Anteriores.Count > 0;
        var mediaAnterior = temAnterior ? ModeloDaFolha.Media(Anteriores, Selecionado) : 0;
        decimal? variacao = mediaAnterior == 0 ? null : (ModeloDaFolha.Media(comparaveis, Selecionado) / mediaAnterior) - 1;
        return new(
            Periodo.Sum(Selecionado),
            ModeloDaFolha.Media(Periodo, Selecionado),
            temAnterior ? Anteriores[0].Year : null,
            variacao,
            Periodo.Count(_m.SemSalario.Contains),
            _m.Sobre(Periodo, Selecionado, MedidoSelecionado),
            temAnterior && Anteriores.Sum(MedidoSelecionado) != 0 ? _m.Sobre(Anteriores, Selecionado, MedidoSelecionado) : null,
            Filtro.Obra is null ? _m.Sobre(Periodo, Selecionado, Recebido) : null);
    }

    public ComparacaoDaEstrutura CompararEstrutura() => new(
        _m.Sobre(Periodo, _m.Estrutura),
        _m.Sobre(Periodo, _m.Escritorio),
        _m.Sobre(Periodo, _m.Equipamentos),
        Anteriores.Count > 0 ? _m.Sobre(Anteriores, _m.Estrutura) : null,
        Anteriores.Count > 0 ? Anteriores[0].Year : null,
        _m.Sobre(Periodo, _m.Estrutura, Recebido),
        Periodo.Sum(_m.Escritorio),
        Periodo.Sum(_m.Equipamentos),
        Periodo.Sum(_m.Medido),
        _m.Sobre(Periodo, m => _m.Total(m, Categorias.Parcelamento)),
        _m.Sobre(Periodo, m => _m.Total(m, Categorias.ProcessoTrabalhista)),
        _m.Sobre(Periodo, m => _m.Total(m, Categorias.Retirada)));

    /// <summary>13º e férias pagos em novembro e dezembro de um ano.</summary>
    public decimal PagoNoFimDoAno(int ano) =>
        _m.Total(new(ano, 11, 1), Categorias.DecimoEFerias) + _m.Total(new(ano, 12, 1), Categorias.DecimoEFerias);

    public PicoDoDecimo PreverPico()
    {
        var dados = _m.Dados;
        var (ano, anterior) = (dados.Hoje.Year, dados.Hoje.Year - 1);
        var ultimos = _m.Fechados.TakeLast(3).ToList();
        var base_ = ultimos.Select(m => m.AddMonths(-12)).Where(m => !_m.SemSalario.Contains(m)).ToList();
        decimal Salarios(DateOnly m) => _m.Total(m, Categorias.SalarioDeObra) + _m.Total(m, Categorias.SalarioDoEscritorio);
        var fator = base_.Count == 0 ? 1
            : ModeloDaFolha.Razao(ModeloDaFolha.Media(ultimos, Salarios), ModeloDaFolha.Media(base_, Salarios));

        var vazio = new DecimoTerceiroPago(0, 0);
        var doAno = dados.DecimoTerceiro.GetValueOrDefault(ano, vazio);
        var doAnterior = dados.DecimoTerceiro.GetValueOrDefault(anterior, vazio);
        var primeira = doAno.AntesDeNovembro != 0 ? doAno.AntesDeNovembro : dados.Lancamentos
            .Where(l => l.Categoria == Categorias.DecimoEFerias && l.Data.Year == ano && l.Data < new DateOnly(ano, 11, 1)
                && l.Historico.Contains("13", StringComparison.Ordinal) && PrimeiraParcela().IsMatch(l.Historico))
            .Sum(l => l.Valor);
        // Férias pagas em nov–dez do ano anterior (sem o 13º).
        var ferias = Math.Max(0, PagoNoFimDoAno(anterior) - doAnterior.NovembroDezembro);
        // 2ª parcela ≈ 1ª já paga (as duas são metade do salário).
        var segunda = primeira != 0 ? primeira : doAnterior.NovembroDezembro * fator;
        var lancado = dados.APagar
            .Where(a => a.Categoria == Categorias.DecimoEFerias && a.Mes.Year == ano && a.Mes.Month >= 11)
            .Sum(a => a.Valor);
        return new(
            (segunda + (ferias * fator)) * 1.08m, lancado, segunda, ferias * fator, primeira, ferias, fator,
            _m.Total(new(anterior, 12, 1), Categorias.Plr));
    }

    public EncargosSobreSalario Encargos()
    {
        var (ano, anterior) = (_m.Dados.Hoje.Year, _m.Dados.Hoje.Year - 1);
        decimal Inss(DateOnly m) => _m.Total(m, Categorias.Inss);
        decimal Fgts(DateOnly m) => _m.Total(m, Categorias.Fgts);
        var referencia = _m.Fechados.Where(m => m.Year == anterior && !_m.SemSalario.Contains(m)).ToList();
        var doAno = _m.Fechados.Where(m => m.Year == ano).ToList();
        var razaoAnterior = ModeloDaFolha.Razao(referencia.Sum(Inss), referencia.Sum(Fgts));
        var razaoAtual = ModeloDaFolha.Razao(doAno.Sum(Inss), doAno.Sum(Fgts));

        // Mês com INSS abaixo da metade do normal RECENTE (mediana do INSS ÷ FGTS nos 6 meses anteriores).
        decimal? Relacao(DateOnly m) => Fgts(m) > 0 ? Inss(m) / Fgts(m) : null;
        bool Baixo(DateOnly m)
        {
            var antes = Enumerable.Range(1, 6).Select(i => Relacao(m.AddMonths(-i))).OfType<decimal>().Order().ToList();
            return Relacao(m) is { } x && antes.Count > 0 && x < antes[antes.Count / 2] * 0.5m;
        }

        var baixos = Periodo.Where(Baixo).ToList();
        var vencidos = _m.Dados.APagar
            .Where(a => a.Categoria == Categorias.Inss && a.PrimeiraData < _m.Dados.Hoje)
            .OrderBy(a => a.PrimeiraData)
            .ToList();
        var ultimos = Periodo.TakeLast(8)
            .Select(m => new EncargosDoMes(
                m, Inss(m), Fgts(m), _m.Salario(m) == 0 ? null : (Inss(m) + Fgts(m)) / _m.Salario(m), baixos.Contains(m)))
            .ToList();
        return new(
            ModeloDaFolha.Razao(Periodo.Sum(Inss), Periodo.Sum(_m.Salario)),
            ModeloDaFolha.Razao(Periodo.Sum(Fgts), Periodo.Sum(_m.Salario)),
            baixos, vencidos.Sum(v => v.Valor), vencidos.Count == 0 ? null : vencidos[0].PrimeiraData,
            razaoAnterior, razaoAtual, doAno.Count > 0 && razaoAtual < razaoAnterior * 0.7m, ultimos);
    }

    public int Rescisoes(IReadOnlyCollection<DateOnly> meses) => _m.Dados.Lancamentos.Count(l =>
        l.Categoria == Categorias.Rescisao && meses.Contains(PrimeiroDia(l.Data))
        && (Filtro.Local is null || l.Local == Filtro.Local)
        && (Filtro.Obra is null || _m.GrupoDoCentro(l.Centro) == Filtro.Obra));

    public decimal SobreSalario(DateOnly mes) => ModeloDaFolha.Razao(Selecionado(mes), _m.Salario(mes));

    public decimal RescisoesSobreSalarioDoPeriodo() => ModeloDaFolha.Razao(Periodo.Sum(Selecionado), Periodo.Sum(_m.Salario));

    public IReadOnlyList<MesDaFolha> GraficoPrincipal()
    {
        var razao = _m.Movel(Visiveis, Selecionado, MedidoSelecionado);
        var filtrado = Filtro.Obra is not null || Filtro.Tipo is not null || Filtro.Local is not null;
        return [.. Visiveis.Select((mes, i) =>
        {
            var antes = mes.AddMonths(-12);
            var comparavel = mes < _m.MesAtual && antes >= _m.Meses[0] && !_m.SemSalario.Contains(antes);
            return new MesDaFolha(
                mes, mes == _m.MesAtual, [.. Series.Select(s => DaSerie(mes, s))], Selecionado(mes),
                comparavel ? Selecionado(antes) : null, razao[i],
                !filtrado && _m.SemSalario.Contains(mes),
                Filtro.Obra is null && Filtro.Tipo is null or Serie.DecimoFeriasPlr && _m.Total(mes, Categorias.Plr) > 50_000m);
        })];
    }

    public IReadOnlyList<ObraNaFolha> OndeEstaAFolha()
    {
        var categorias = CategoriasDoTipo;
        decimal DoGrupo(string g, DateOnly m) => categorias.Sum(c => _m.DoGrupo(m, g, c));
        var linhas = _m.Grupos
            .Where(g => Filtro.Local is null || _m.LocalDoGrupo(g) == Filtro.Local)
            .Select(g => (
                Nome: g,
                Media: ModeloDaFolha.Media(Periodo, m => DoGrupo(g, m)),
                Total: Periodo.Sum(m => DoGrupo(g, m)),
                Medido: Periodo.Sum(m => _m.MedidoDoGrupo(g, m))))
            .Where(o => o.Total > 0)
            .OrderByDescending(o => o.Media)
            .ToList();
        var razoes = linhas.Where(o => o.Nome != Categorias.GrupoEscritorio && o.Medido > 0)
            .Select(o => o.Total / o.Medido).Order().ToList();
        var mediana = razoes.Count == 0 ? 0 : razoes[razoes.Count / 2];

        return [.. linhas.Select(o =>
        {
            decimal? razao = o.Medido == 0 ? null : o.Total / o.Medido;
            var pesada = o.Nome != Categorias.GrupoEscritorio && razao is { } r && mediana > 0 && r > mediana * 1.5m
                && (Filtro.Tipo is not null || r > 0.3m);
            var rescisoes = Filtro.Tipo != Categorias.Rescisao ? 0 : _m.Dados.Lancamentos.Count(l =>
                l.Categoria == Categorias.Rescisao && Periodo.Contains(PrimeiroDia(l.Data)) && _m.GrupoDoCentro(l.Centro) == o.Nome);
            return new ObraNaFolha(o.Nome, o.Media, o.Total, o.Medido, razao, pesada, rescisoes);
        })];
    }

    public IReadOnlyList<MesDaEstrutura> GraficoDaEstrutura()
    {
        var total = _m.Movel(Visiveis, _m.Estrutura);
        var escritorio = _m.Movel(Visiveis, _m.Escritorio);
        return [.. Visiveis.Select((m, i) => new MesDaEstrutura(
            m, m == _m.MesAtual, _m.Escritorio(m) - _m.EscritorioGastoUnico(m), _m.EscritorioGastoUnico(m),
            _m.Equipamentos(m), _m.InssDoEscritorio(m), _m.Medido(m), total[i], escritorio[i]))];
    }

    public IReadOnlyList<ParteDeCem> DeCadaCem() =>
    [
        new("Escritório", _m.Sobre(Periodo, _m.Escritorio), false),
        new("Equipamentos (manutenção)", _m.Sobre(Periodo, _m.Equipamentos), false),
        new("Parcelamento da Receita", _m.Sobre(Periodo, m => _m.Total(m, Categorias.Parcelamento)), true),
        new("Processos trabalhistas (acordos e custas)", _m.Sobre(Periodo, m => _m.Total(m, Categorias.ProcessoTrabalhista)), true),
        new("Retirada de sócios", _m.Sobre(Periodo, m => _m.Total(m, Categorias.Retirada)), true),
    ];

    /// <summary>Depósitos recursais parados no ano: podem voltar, não são custo.</summary>
    public (int Ano, decimal Valor) Depositos()
    {
        var ano = Filtro.Ano ?? _m.Dados.Hoje.Year;
        return (ano, _m.Meses.Where(m => m.Year == ano).Sum(m => _m.Total(m, Categorias.DepositoRecursal)));
    }

    /// <summary>Lançamentos de um mês da folha, abertos pelo Tipo, Local e Obra da página.</summary>
    public RecorteDeLancamentos AbrirFolha(DateOnly mes)
    {
        var titulo = $"{(Filtro.Tipo is null ? "Folha" : Series[0].Nome)} · {Comum.Texto.Mes(mes)}"
            + (Filtro.Local is null ? string.Empty : " · " + Categorias.NomeDoLocal(Filtro.Local).ToLowerInvariant())
            + (Filtro.Obra is null ? string.Empty : " · " + Filtro.Obra);
        return new(titulo, Lancamentos(mes, CategoriasDoTipo, l =>
            (Filtro.Local is null || l.Local == Filtro.Local)
            && (Filtro.Obra is null || _m.GrupoDoCentro(l.Centro) == Filtro.Obra)));
    }

    /// <summary>Lançamentos de um mês da estrutura, que não segue Tipo, Local e Obra.</summary>
    public RecorteDeLancamentos AbrirEstrutura(DateOnly mes) => new(
        "Estrutura · " + Comum.Texto.Mes(mes),
        Lancamentos(
            mes, [.. Categorias.DoEscritorio, Categorias.Inss, Categorias.Equipamentos],
            l => l.Local is Categorias.LocalEscritorio or Categorias.LocalEquipamentos));

    private static DateOnly PrimeiroDia(DateOnly data) => new(data.Year, data.Month, 1);

    private decimal Recebido(DateOnly mes) => _m.Total(mes, Categorias.Recebido);

    private List<LancamentoDaFolha> Lancamentos(
        DateOnly mes, IReadOnlyList<string> categorias, Func<LancamentoDaFolha, bool> filtro) =>
        [.. _m.Dados.Lancamentos
            .Where(l => PrimeiroDia(l.Data) == mes && categorias.Contains(l.Categoria) && filtro(l))
            .OrderByDescending(l => l.Valor)];

    [GeneratedRegex(@"(1[ªAºO]?\s*PARC|PRIMEIRA\s*PARC|ADIANT[^ ]*\s+D[OE]\s+13|13.{0,12}1[ªAºO]?\s*PARC)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex PrimeiraParcela();
}
