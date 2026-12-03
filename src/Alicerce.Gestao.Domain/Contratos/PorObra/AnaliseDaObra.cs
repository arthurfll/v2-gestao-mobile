using System.Globalization;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.PorObra;

/// <summary>
/// Porte dos cálculos de <c>montarPorObra</c> (frontend/src/paginas/contratos/porobra.ts), mockup v2 aprovado em
/// 23/09/2026: um contrato, inteiro ou só uma das suas obras.
/// </summary>
public sealed class AnaliseDaObra
{
    /// <summary>Quantas colunas o gráfico de medições mostra (as mais recentes).</summary>
    public const int ColunasDoGrafico = 24;

    private static readonly (string Etapa, string Nome)[] OrdemDasEtapas =
    [
        (EtapasDaMedicao.EmPreparacao, "Em preparação na obra"), (EtapasDaMedicao.FaltaProtocolar, "Falta protocolar"),
        (EtapasDaMedicao.NoOrgao, "Protocolada · em análise"), (EtapasDaMedicao.Empenho, "Aguardando empenho"),
        (EtapasDaMedicao.Pagamento, "Aguardando pagamento"), (EtapasDaMedicao.Reajuste, "Reajustes"),
    ];

    /// <param name="obra">Zero para todas as obras do contrato; com uma obra só, é sempre ela.</param>
    public AnaliseDaObra(ModeloDeContratos modelo, int contrato, int obra)
    {
        Modelo = modelo;
        Contrato = modelo.Contrato(contrato) ?? throw new ArgumentException("Contrato fora dos dados.", nameof(contrato));
        Obras = [.. modelo.Dados.Obras.Where(o => o.Contrato == contrato)];
        ObraId = Obras.Count == 1 ? Obras[0].Id : Obras.Any(o => o.Id == obra) ? obra : 0;
        Medicoes = [.. Contrato.Medicoes
            .Where(m => ObraId == 0 || m.Obra.Id == ObraId)
            .OrderBy(m => m.Dados.Competencia)
            .ThenBy(m => m.Dados.Bm ?? 0)];
        Pendentes = [.. Medicoes.Where(m => m.Pendente > 0)];
        SemProtocolo = [.. Pendentes.Where(m => !m.Reajuste && !m.NoOrgao)];
    }

    public ModeloDeContratos Modelo { get; }

    public ContratoAnalisado Contrato { get; }

    public IReadOnlyList<ObraDoContrato> Obras { get; }

    public int ObraId { get; }

    public ObraDoContrato? Obra => ObraId == 0 ? null : Modelo.Obra(ObraId);

    public bool Varias => Obras.Count > 1;

    /// <summary>Uma obra de um contrato com várias: o saldo e o valor são do contrato inteiro.</summary>
    public bool Parcial => ObraId != 0 && Varias;

    public bool TodasDeVarias => ObraId == 0 && Varias;

    public IReadOnlyList<MedicaoAnalisada> Medicoes { get; }

    public IReadOnlyList<MedicaoAnalisada> Pendentes { get; }

    public IReadOnlyList<MedicaoAnalisada> SemProtocolo { get; }

    public decimal Medido => Medicoes.Sum(m => m.Dados.Bruto);

    public decimal Recebido => Medicoes.Sum(m => m.Recebido);

    public decimal Retencao => Medicoes.Sum(m => m.Dados.Retencao);

    public decimal Pendente => Pendentes.Sum(m => m.Pendente);

    public IReadOnlyList<CentroLigado> Centros => [.. ObraId != 0
        ? Modelo.Dados.CentrosDasObras.Where(c => c.Dono == ObraId)
        : Modelo.Dados.CentrosDosContratos.Where(c => c.Dono == Contrato.Id)];

    /// <summary>O órgão da obra escolhida ou da primeira do contrato.</summary>
    public string? Orgao => (Obra ?? Obras.FirstOrDefault())?.Orgao;

    /// <summary>Os municípios são do contrato: somem quando se olha uma obra entre várias.</summary>
    public IReadOnlyList<string> Cidades => TodasDeVarias || !Varias ? Contrato.Cidades : [];

    /// <summary>Valor do contrato para as linhas de referência; zero quando não se aplica.</summary>
    public decimal ValorDeReferencia => !Parcial && !Contrato.SemValor && !Contrato.Concluido ? Contrato.Total : 0;

    public static IReadOnlyList<ContratoAnalisado> ContratosComMedicao(ModeloDeContratos modelo) =>
        [.. modelo.Contratos
            .Where(k => k.Medicoes.Count > 0 && (k.Dados.Situacao == ContratoCadastrado.Ativa || k.Concluido))
            .OrderBy(k => k.Nome, StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), false))];

    /// <summary>O contrato pedido (vindo da Carteira) ou o que tem mais a receber.</summary>
    public static int? ContratoInicial(ModeloDeContratos modelo, int? pedido) =>
        pedido is { } id && modelo.Contrato(id) is not null
            ? id
            : ContratosComMedicao(modelo).OrderByDescending(k => k.AReceber).FirstOrDefault()?.Id
                ?? modelo.Contratos.FirstOrDefault()?.Id;

    public IReadOnlyList<ColunaDeMedicoes> Colunas()
    {
        var colunas = TodasDeVarias
            ? Medicoes.GroupBy(m => m.Dados.Competencia).Select(g => new ColunaDeMedicoes(g.Key, [.. g]))
            : Medicoes.Select(m => new ColunaDeMedicoes(m.Dados.Competencia, [m]));
        return [.. colunas.TakeLast(ColunasDoGrafico)];
    }

    public IReadOnlyList<EtapaDoAReceber> Etapas() =>
        [.. OrdemDasEtapas.Select(e => new EtapaDoAReceber(e.Etapa, e.Nome, [.. Pendentes.Where(m => m.Etapa == e.Etapa)]))];

    /// <summary>Reajustes de um mesmo protocolo juntos; o resto, medição a medição. Primeiro o mais parado.</summary>
    public IReadOnlyList<IReadOnlyList<MedicaoAnalisada>> GruposPendentes() =>
        [.. Pendentes
            .GroupBy(m => m.Reajuste && !string.IsNullOrEmpty(m.Dados.Protocolo) ? "R|" + m.Dados.Protocolo : "M|" + m.Dados.Id)
            .Select(g => (IReadOnlyList<MedicaoAnalisada>)[.. g])
            .OrderByDescending(g => g[0].Nivel)
            .ThenByDescending(g => g.Sum(m => m.Pendente))];

    public IReadOnlyList<RecebimentoNaObra> Recebimentos() =>
        [.. Medicoes.SelectMany(m => m.Recebimentos.Select(r => new RecebimentoNaObra(r, m)))
            .OrderByDescending(r => r.Recebimento.Data)];

    /// <summary>Do mês da primeira medição ao mês de hoje.</summary>
    public IReadOnlyList<MesAcumulado> Acumulado()
    {
        if (Medicoes.Count == 0)
        {
            return [];
        }

        var meses = new List<MesAcumulado>();
        var porMes = Medicoes.ToLookup(m => PrimeiroDia(m.Dados.Competencia));
        var fim = PrimeiroDia(Modelo.Dados.Hoje);
        decimal medido = 0, recebido = 0, retencao = 0;
        for (var mes = PrimeiroDia(Medicoes[0].Dados.Competencia); mes <= fim; mes = mes.AddMonths(1))
        {
            medido += porMes[mes].Sum(m => m.Dados.Bruto);
            recebido += porMes[mes].Sum(m => m.Recebido);
            retencao += porMes[mes].Sum(m => m.Dados.Retencao);
            meses.Add(new(mes, medido, recebido, retencao));
        }

        return meses;
    }

    private static DateOnly PrimeiroDia(DateOnly data) => new(data.Year, data.Month, 1);
}
