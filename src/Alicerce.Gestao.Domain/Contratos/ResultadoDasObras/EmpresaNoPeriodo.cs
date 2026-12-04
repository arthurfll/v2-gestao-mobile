namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>O resultado da empresa num período (<c>geral</c> e <c>passosCascata</c>, resultado/desenho.ts).</summary>
public sealed record EmpresaNoPeriodo
{
    public required decimal ReceitaEmExecucao { get; init; }

    public required decimal ReceitaDasOutras { get; init; }

    public required decimal CustoEmExecucao { get; init; }

    public required decimal CustoDasOutras { get; init; }

    public required decimal EquipamentoProprio { get; init; }

    public required decimal Frota { get; init; }

    public required decimal Escritorio { get; init; }

    public required decimal Impostos { get; init; }

    public required decimal Operacional { get; init; }

    public required decimal Financiamentos { get; init; }

    public required decimal Investimentos { get; init; }

    public required decimal Retirada { get; init; }

    public required decimal Adiantamento { get; init; }

    public required decimal GuiasDaMatriz { get; init; }

    public required decimal ParcelasDaFrota { get; init; }

    public required decimal FinanciamentosLancados { get; init; }

    public required decimal ComprasDeMaquinas { get; init; }

    public decimal Receita => ReceitaEmExecucao + ReceitaDasOutras;

    public decimal MargemEmExecucao => ReceitaEmExecucao - CustoEmExecucao;

    public decimal MargemNasObras => Receita - CustoEmExecucao - CustoDasOutras;

    public decimal Estrutura => Frota + Escritorio + Impostos;

    public decimal Final => Operacional - Financiamentos - Investimentos - Retirada;

    public static EmpresaNoPeriodo De(RecorteDoResultado recorte, Func<DateOnly, bool> noPeriodo)
    {
        var modelo = recorte.Modelo;
        var eco = recorte.Economica;
        var comContrato = CentrosComContrato(modelo);
        decimal receitaAtivas = 0, receitaOutras = 0, custoAtivas = 0, custoOutras = 0, proprio = 0;
        foreach (var k in modelo.Contratos)
        {
            var receita = recorte.Receita(k.Id, noPeriodo);
            var custo = recorte.Custo(k.Id, noPeriodo);
            if (k.Ativo)
            {
                receitaAtivas += receita;
                custoAtivas += custo.Total;
            }
            else
            {
                receitaOutras += receita;
                custoOutras += custo.Total;
            }

            proprio += custo.Proprio;
        }

        Custos Gastos(Func<int, bool> filtro) => modelo.Gastos(recorte.Tipo, modelo.TodosOsCentros.Where(filtro), noPeriodo);

        var semContrato = Gastos(sk => modelo.Tipo(sk) == TipoDeCentro.Obra && !comContrato.Contains(sk));
        custoOutras += semContrato.Total;
        proprio += semContrato.Proprio;
        var equipamentos = Gastos(sk => modelo.Tipo(sk) == TipoDeCentro.Equipamentos);
        var matriz = Gastos(sk => modelo.Tipo(sk) == TipoDeCentro.Administracao);
        var todos = Gastos(_ => true);
        var frota = equipamentos.Total - equipamentos.Proprio;
        var escritorio = matriz.Total - matriz.Proprio - matriz.Impostos;
        var impostos = eco ? 0 : matriz.Impostos;
        var margem = receitaAtivas + receitaOutras - custoAtivas - custoOutras;
        return new()
        {
            ReceitaEmExecucao = receitaAtivas,
            ReceitaDasOutras = receitaOutras,
            CustoEmExecucao = custoAtivas,
            CustoDasOutras = custoOutras,
            EquipamentoProprio = proprio,
            Frota = frota,
            Escritorio = escritorio,
            Impostos = impostos,
            Operacional = margem + (eco ? proprio : 0) - frota - escritorio - impostos,

            // Econômica (auditoria de 08/10/2026): parcela de financiamento e compra de máquina são caixa, não resultado.
            Financiamentos = eco ? 0 : todos[CategoriaDeGasto.Financeiro],
            Investimentos = eco ? 0 : todos[CategoriaDeGasto.Investimento],
            Retirada = todos[CategoriaDeGasto.Retirada],
            Adiantamento = todos.Adiantamento,
            GuiasDaMatriz = matriz.Impostos,
            ParcelasDaFrota = equipamentos[CategoriaDeGasto.Financeiro],
            FinanciamentosLancados = todos[CategoriaDeGasto.Financeiro],
            ComprasDeMaquinas = todos[CategoriaDeGasto.Investimento],
        };
    }

    /// <summary>Contratos que não estão em execução e centros de obra sem contrato, do maior para o menor.</summary>
    public static IReadOnlyList<OutraObra> Outras(RecorteDoResultado recorte)
    {
        var modelo = recorte.Modelo;
        var eco = recorte.Economica;
        var comContrato = CentrosComContrato(modelo);
        decimal Recebido(IReadOnlySet<int> centros) => modelo.Dados.Recebidos
            .Where(r => centros.Contains(r.Sk) && recorte.NoPeriodo(r.Mes)).Sum(r => r.Valor);

        OutraObra DoContrato(ContratoNoResultado k)
        {
            var receita = recorte.Receita(k.Id, recorte.NoPeriodo);
            var custo = recorte.Custo(k.Id, recorte.NoPeriodo).Total;
            var recebido = eco && receita == 0 ? Recebido(modelo.CentrosDe(k.Id)) : 0;
            return new(k.Id, k.Nome, k.Situacao, receita, custo, recebido > 1000 ? recebido : 0);
        }

        var outras = modelo.Contratos.Where(k => !k.Ativo)
            .Select(DoContrato)
            .Where(o => o.Receita != 0 || o.Custo != 0)
            .ToList();
        var soltos = modelo.Dados.Centros
            .Where(c => c.Tipo == TipoDeCentro.Obra && !comContrato.Contains(c.Sk))
            .OrderBy(c => c.Sk);
        foreach (var centro in soltos)
        {
            var custo = modelo.Gastos(recorte.Tipo, [centro.Sk], recorte.NoPeriodo).Total;
            var recebido = Recebido(new HashSet<int> { centro.Sk });
            if (custo > 1000 || recebido > 1000)
            {
                outras.Add(new(null, centro.Nome, "sem contrato", eco ? 0 : recebido, custo, eco && recebido > 1000 ? recebido : 0));
            }
        }

        return [.. outras.OrderByDescending(o => o.Custo + o.Receita)];
    }

    public IReadOnlyList<PassoDaCascata> Cascata(TipoDeAnalise tipo)
    {
        var eco = tipo == TipoDeAnalise.Economica;
        var receita = eco ? "Medido" : "Recebido";
        var cascata = new List<PassoDaCascata>();
        var acumulado = 0m;
        void Passo(string nome, decimal valor, TipoDePasso especie)
        {
            var de = especie == TipoDePasso.Total ? 0 : acumulado;
            acumulado = especie == TipoDePasso.Total ? valor : acumulado + valor;
            cascata.Add(new(nome, valor, especie, de, acumulado));
        }

        Passo($"{receita} em execução", ReceitaEmExecucao, TipoDePasso.Total);
        Passo($"{receita} outras obras", ReceitaDasOutras, TipoDePasso.Soma);
        Passo("Custo em execução", -CustoEmExecucao, TipoDePasso.Subtracao);
        Passo("Custo outras obras", -CustoDasOutras, TipoDePasso.Subtracao);
        if (eco)
        {
            Passo("Aluguel próprio (volta)", EquipamentoProprio, TipoDePasso.Soma);
        }

        Passo("Margem da empresa nas obras", MargemNasObras + (eco ? EquipamentoProprio : 0), TipoDePasso.Total);
        Passo("Frota (real)", -Frota, TipoDePasso.Subtracao);
        Passo("Escritório e Matriz", -Escritorio, TipoDePasso.Subtracao);
        if (!eco)
        {
            Passo("Impostos (guias)", -Impostos, TipoDePasso.Subtracao);
        }

        Passo("Resultado operacional", Operacional, TipoDePasso.Total);
        if (!eco)
        {
            Passo("Financiamentos e juros", -Financiamentos, TipoDePasso.Subtracao);
            Passo("Investimentos", -Investimentos, TipoDePasso.Subtracao);
        }

        Passo("Retirada de sócios", -Retirada, TipoDePasso.Subtracao);
        Passo(eco ? "Depois da retirada" : "Resultado final", Final, TipoDePasso.Total);
        return cascata;
    }

    private static HashSet<int> CentrosComContrato(ModeloDoResultado modelo) =>
        [.. modelo.Contratos.SelectMany(k => modelo.CentrosDe(k.Id))];
}
