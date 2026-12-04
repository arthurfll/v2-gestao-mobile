using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Contratos;

/// <summary>
/// O resultado das obras sobre os mesmos contratos inventados da Carteira, com gastos sorteados (docs/adr/0005).
/// </summary>
internal static class ResultadoInventado
{
    private const int Escritorio = 901;
    private const int Frota = 902;
    private const int SemContrato = 903;

    // A parte do medido que vira custo em cada contrato: o 3 dá prejuízo.
    private static readonly Dictionary<int, decimal> PesoDoCusto = new()
    {
        [1] = 0.68m,
        [2] = 0.74m,
        [3] = 1.12m,
        [4] = 0.8m,
        [5] = 0.7m,
        [7] = 0.78m,
        [8] = 0.66m,
    };

    public static DadosDoResultado Gerar(DateOnly hoje, EscopoObras escopo)
    {
        var carteira = CarteiraInventada.Gerar(hoje, escopo);
        var restrito = escopo == EscopoObras.Lista;
        var sorteio = new Sorteio(47);
        var mesAtual = new DateOnly(hoje.Year, hoje.Month, 1);
        var obras = carteira.Obras.ToDictionary(o => o.Id, o => o.Contrato);

        var contratos = carteira.Contratos.Select(k => new ContratoNoResultado(
            k.Id, k.Nome, k.Situacao, "Órgão Fictício", k.Valor ?? 0, k.Aditivo ?? 0, k.Id != 3, k.Id != 8)).ToList();
        var centros = contratos
            .Select(k => new CentroDoResultado(600 + k.Id, $"Centro Fictício {k.Id}", TipoDeCentro.Obra, k.Id))
            .ToList();
        if (!restrito)
        {
            centros.Add(new(Escritorio, "Escritorio Central", TipoDeCentro.Administracao, null));
            centros.Add(new(Frota, "Equipamentos", TipoDeCentro.Equipamentos, null));
            centros.Add(new(SemContrato, "Centro Fictício Avulso", TipoDeCentro.Obra, null));
        }

        var medicoes = carteira.Medicoes.Where(m => m.Competencia < mesAtual).Select(m =>
        {
            var liquido = m.Bruto - m.Retencao;
            var recebido = m.Paga ? liquido : m.RecebidoErp ?? 0;
            var recebimento = m.Competencia.AddDays(45);
            return new MedicaoNoResultado(
                obras[m.Obra], m.Id, m.Bm, m.Tipo == TipoDeMedicao.Reajuste, m.Competencia, m.Bruto, m.Status, recebido,
                recebido == 0 ? null : recebimento < hoje ? recebimento : hoje.AddDays(-2), liquido, m.Retencao,
                m.Id % 5 == 0, m.Pendente);
        }).ToList();

        var economico = new List<LancamentoEconomico>();
        var pagos = new List<LancamentoPago>();
        var recebidos = new List<RecebidoNoMes>();
        var fornecedores = new List<CompraDeFornecedor>();

        void Gastar(int sk, DateOnly mes, decimal total)
        {
            (string Categoria, string Tipo, decimal Parte, bool DoGrupo)[] partes =
            [
                (CategoriaDeGasto.Insumos, "Cimento fictício", 0.34m, false), (CategoriaDeGasto.Insumos, "Aço fictício", 0.12m, false),
                (CategoriaDeGasto.MaoDeObra, "Folha própria", 0.24m, false), (CategoriaDeGasto.Equipamentos, "Locação", 0.07m, false),
                (CategoriaDeGasto.Equipamentos, "Máquinas do grupo", 0.08m, true), (CategoriaDeGasto.Terceiros, "Empreitada", 0.1m, false),
                (CategoriaDeGasto.Outras, "Diversos", 0.05m, false),
            ];
            foreach (var (categoria, tipo, parte, doGrupo) in partes)
            {
                var valor = Math.Round(total * parte * sorteio.Entre(0.85m, 1.15m), 2);
                economico.Add(new(sk, mes, "CUSTO_OBRA", categoria, tipo, doGrupo, false, valor, false));
                pagos.Add(new(sk, mes, "CUSTO_OBRA", categoria, false, Math.Round(valor * 0.94m, 2), tipo));
                fornecedores.Add(new(sk, mes, doGrupo ? "CONSTRUTORA ALICERCE (fictício)" : $"Fornecedor de {tipo}", tipo, valor));
            }
        }

        foreach (var k in contratos)
        {
            var sk = 600 + k.Id;
            foreach (var mes in medicoes.Where(m => m.Contrato == k.Id).GroupBy(m => m.Mes).OrderBy(g => g.Key))
            {
                if (mes.Key >= ModeloDoResultado.Inicio)
                {
                    Gastar(sk, mes.Key, mes.Sum(m => m.Valor) * PesoDoCusto.GetValueOrDefault(k.Id, 0.75m));
                }
            }

            recebidos.AddRange(medicoes
                .Where(m => m.Contrato == k.Id && m.UltimoRecebimento is { } r && r < mesAtual && r >= ModeloDoResultado.Inicio)
                .GroupBy(m => new DateOnly(m.UltimoRecebimento!.Value.Year, m.UltimoRecebimento!.Value.Month, 1))
                .Select(g => new RecebidoNoMes(sk, g.Key, g.Sum(m => m.RecebidoLiquido))));
        }

        if (!restrito)
        {
            for (var mes = mesAtual.AddMonths(-12); mes < mesAtual; mes = mes.AddMonths(1))
            {
                if (mes < ModeloDoResultado.Inicio)
                {
                    continue;
                }

                Gastar(Escritorio, mes, sorteio.Entre(90_000, 140_000));
                Gastar(Frota, mes, sorteio.Entre(40_000, 70_000));
                Gastar(SemContrato, mes, sorteio.Entre(5_000, 12_000));
                var parcela = sorteio.Entre(30_000, 45_000);
                economico.Add(new(Frota, mes, "NAO_OBRA", CategoriaDeGasto.Financeiro, "Parcela", false, false, parcela, false));
                pagos.Add(new(Frota, mes, "NAO_OBRA", CategoriaDeGasto.Financeiro, false, parcela, string.Empty));
                economico.Add(new(Escritorio, mes, "CUSTO_OBRA", CategoriaDeGasto.Outras, "Retirada", false, true, 25_000, false));
                pagos.Add(new(Escritorio, mes, "CUSTO_OBRA", CategoriaDeGasto.Outras, true, 25_000, string.Empty));
            }
        }

        return new(
            hoje,
            restrito,
            contratos,
            centros,
            medicoes,
            economico,
            pagos,
            recebidos,
            [new(601, 310_000, 45_000), new(602, 96_000, 0), new(603, 210_500.40m, 210_500.40m)],
            fornecedores,
            restrito ? [] : ["Centro Fictício Fora dos Números"],
            [],
            [],
            [],
            [
                new(11, 1, 180_000, mesAtual.AddMonths(-1)), new(12, 1, 0, mesAtual.AddMonths(-2)), new(21, 2, 42_500, mesAtual.AddMonths(-1)),
                new(31, 3, 0, null),
            ]);
    }
}
