namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>O detalhamento de uma obra no recorte (<c>detalhe</c>, resultado/desenho.ts).</summary>
public sealed class ObraNoRecorte(RecorteDoResultado recorte, ContratoNoResultado contrato)
{
    public ContratoNoResultado Contrato => contrato;

    public (DateOnly De, DateOnly Ate) Janela => recorte.JanelaDaObra(contrato.Id);

    private ModeloDoResultado Modelo => recorte.Modelo;

    public decimal MedidoAntesDoInicio =>
        Modelo.TodasAsMedicoes(contrato.Id).Where(m => m.Mes < ModeloDoResultado.Inicio).Sum(m => m.Valor);

    /// <summary>Dias entre o fim do mês medido e o último recebimento.</summary>
    public static int? DiasParaReceber(MedicaoNoResultado m) => m.UltimoRecebimento is { } recebimento
        ? recebimento.DayNumber - m.Mes.AddMonths(1).AddDays(-1).DayNumber
        : null;

    public LinhaDaObra Linha() => recorte.Linha(contrato, recorte.NoPeriodo, recorte.Escritorio(recorte.NoPeriodo).Taxa);

    public (decimal Total, decimal Vencido) APagar()
    {
        var centros = Modelo.CentrosDe(contrato.Id);
        var titulos = Modelo.Dados.APagar.Where(a => centros.Contains(a.Sk)).ToList();
        return (titulos.Sum(a => a.Total), titulos.Sum(a => a.Vencido));
    }

    public IReadOnlyList<MesDaObra> Meses()
    {
        var (de, ate) = Janela;
        return [.. Modelo.Meses.Where(m => m >= de && m <= ate).Select(mes =>
        {
            var baseDoMes = recorte.Base(contrato.Id, m => m == mes);
            return new MesDaObra(
                mes, recorte.Receita(contrato.Id, m => m == mes), recorte.Custo(contrato.Id, m => m == mes),
                baseDoMes.BaseDoPercentual, baseDoMes.Bloqueada);
        })];
    }

    /// <summary>Acumulado desde o começo do período, inclusive o que veio antes da janela do gráfico.</summary>
    public IReadOnlyList<MesAcumuladoDaObra> Acumulado()
    {
        var de = Janela.De;
        bool Antes(DateOnly m) => recorte.NoPeriodo(m) && m < de;
        var receita = recorte.Receita(contrato.Id, Antes);
        var custo = recorte.Custo(contrato.Id, Antes).Total;
        var anterior = recorte.Base(contrato.Id, Antes);
        var meses = Meses();
        var bases = RegrasDoResultado.BaseAcumulada(
            meses.Select(m => new MesDaBase(m.Mes, m.Base, m.Bloqueado)), anterior.BaseDoPercentual, anterior.Bloqueada);
        var acumulado = new List<MesAcumuladoDaObra>(meses.Count);
        foreach (var (mes, ate) in meses.Zip(bases))
        {
            receita += mes.Receita;
            custo += mes.Custos.Total;
            acumulado.Add(new(mes.Mes, receita, custo, ate.Base, ate.Bloqueado, mes.Receita, mes.Custos.Total));
        }

        return acumulado;
    }

    public IReadOnlyList<FornecedorDaObra> Fornecedores()
    {
        var centros = Modelo.CentrosDe(contrato.Id);
        return [.. Modelo.Dados.Fornecedores
            .Where(f => centros.Contains(f.Sk) && recorte.NoPeriodo(f.Mes))
            .GroupBy(f => f.Fornecedor)
            .Select(g => new FornecedorDaObra(
                g.Key,
                g.Sum(f => f.Valor),
                g.GroupBy(f => f.Grupo).OrderByDescending(x => x.Sum(f => f.Valor)).First().Key))
            .OrderByDescending(f => f.Valor)];
    }

    /// <summary>As anteriores a jan/25 só aparecem em "toda a obra", como informação.</summary>
    public IReadOnlyList<MedicaoNoResultado> Medicoes() =>
        [.. Modelo.TodasAsMedicoes(contrato.Id)
            .Where(m => m.Mes < ModeloDoResultado.Inicio ? recorte.Periodo == TipoDePeriodo.Tudo : recorte.NoPeriodo(m.Mes))
            .OrderByDescending(m => m.Mes)
            .ThenByDescending(m => m.Bm ?? 0)];
}
