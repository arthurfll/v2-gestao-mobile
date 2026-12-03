using System.Text.RegularExpressions;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>
/// Porte dos cálculos de <c>montar</c> (frontend/src/paginas/acompanhamento/desenho.ts), com as decisões de
/// 23/09/2026: sem prazo de protocolo, sem responsável, sem notificações; no órgão, 30/60 dias sem andamento.
/// </summary>
public sealed partial class AnaliseDoAcompanhamento
{
    /// <summary>Dias sem andamento no órgão: laranja / vermelho (confirmado em 23/09).</summary>
    public const int LimiteDeAtencao = 30;

    public const int LimiteCritico = 60;

    /// <summary>Quantos contratos o quadro "a receber por contrato" mostra.</summary>
    public const int ContratosNoQuadro = 7;

    public AnaliseDoAcompanhamento(DadosDoAcompanhamento dados)
    {
        Dados = dados;
        Linhas = [.. dados.Receber.Select(Analisar)];
        Medicoes = [.. Linhas.Where(l => l.Dados.Tipo == TipoDeMedicao.Medicao)];
        Processos = [.. Linhas.Where(l => l.Dados.Tipo == TipoDeMedicao.Reajuste)
            .GroupBy(l => string.IsNullOrEmpty(l.Dados.Protocolo) ? "sem protocolo · " + l.Dados.Obra : l.Dados.Protocolo)
            .Select(g => Processo([.. g]))
            .OrderByDescending(p => p.Valor)];
    }

    public DadosDoAcompanhamento Dados { get; }

    /// <summary>Medições e reajustes a receber, na ordem do servidor.</summary>
    public IReadOnlyList<LinhaAReceber> Linhas { get; }

    public IReadOnlyList<LinhaAReceber> Medicoes { get; }

    public IReadOnlyList<ProcessoDeReajuste> Processos { get; }

    public decimal TotalAReceber => Linhas.Sum(l => l.Valor);

    public IReadOnlyList<LinhaAReceber> MedicoesNaEmpresa => [.. Medicoes.Where(l => l.NaEmpresa)];

    public IReadOnlyList<ProcessoDeReajuste> ProcessosNaEmpresa => [.. Processos.Where(p => p.NaEmpresa)];

    public decimal ValorNaEmpresa => MedicoesNaEmpresa.Sum(l => l.Valor) + ProcessosNaEmpresa.Sum(p => p.Valor);

    public IReadOnlyList<LinhaAReceber> MedicoesNoOrgao => [.. Medicoes.Where(l => !l.NaEmpresa)];

    public IReadOnlyList<ProcessoDeReajuste> ProcessosNoOrgao => [.. Processos.Where(p => !p.NaEmpresa)];

    public decimal ValorNoOrgao => MedicoesNoOrgao.Sum(l => l.Valor) + ProcessosNoOrgao.Sum(p => p.Valor);

    public IReadOnlyList<LinhaAReceber> MedicoesParadas => [.. MedicoesNoOrgao.Where(l => l.Nivel == 2)];

    public IReadOnlyList<ProcessoDeReajuste> ProcessosParados => [.. ProcessosNoOrgao.Where(p => p.Nivel == 2)];

    public decimal ValorParado => MedicoesParadas.Sum(l => l.Valor) + ProcessosParados.Sum(p => p.Valor);

    /// <summary>No órgão sem data de andamento: não entra na contagem de dias.</summary>
    public decimal ValorSemData =>
        MedicoesNoOrgao.Where(l => l.SemData).Sum(l => l.Valor) + ProcessosNoOrgao.Where(p => p.SemData).Sum(p => p.Valor);

    public LinhaAReceber? MaisParadaNoOrgao => MedicoesNoOrgao.Where(l => !l.SemData).OrderByDescending(l => l.Dias).FirstOrDefault();

    /// <summary>As medições de uma etapa: paradas há mais tempo, sem data, em atenção e o resto; maiores primeiro.</summary>
    public IReadOnlyList<LinhaAReceber> NaEtapa(EtapaDaEsteira etapa) =>
        [.. Medicoes.Where(l => l.Etapa == etapa).OrderBy(Peso).ThenByDescending(l => l.Valor)];

    public IReadOnlyList<ProcessoDeReajuste> ReajustesSemProtocolo => [.. Processos.Where(p => p.SemProtocolo)];

    public IReadOnlyList<ProcessoDeReajuste> ReajustesNaSop =>
        [.. Processos.Where(p => !p.SemProtocolo)
            .OrderBy(p => p.Nivel == 2 ? 0 : p.Nivel == 1 ? 1 : 2)
            .ThenByDescending(p => p.Valor)];

    public IReadOnlyList<ProcessoPago> Pagos() =>
        [.. Dados.ListaDePagos
            .GroupBy(r => string.IsNullOrEmpty(r.Protocolo) ? "sem · " + r.Id : r.Protocolo)
            .Select(g => new ProcessoPago([.. g.OrderBy(r => r.Bm ?? 0)]))
            .OrderByDescending(p => p.Valor)];

    public ProcessoDeReajuste? ProcessoDa(int medicao) => Processos.FirstOrDefault(p => p.Linhas.Any(l => l.Dados.Id == medicao));

    public LinhaAReceber? Linha(int medicao) => Linhas.FirstOrDefault(l => l.Dados.Id == medicao);

    /// <summary>Do maior a receber para o menor.</summary>
    public IReadOnlyList<ContratoNaEsteira> PorContrato()
    {
        var porNome = Medicoes.ToLookup(l => l.Dados.Contrato);
        return [.. Dados.Contratos
            .Where(k => porNome.Contains(k.Nome))
            .Select(k => new ContratoNaEsteira(
                k, porNome[k.Nome].Where(l => l.NaEmpresa).Sum(l => l.Valor), porNome[k.Nome].Where(l => !l.NaEmpresa).Sum(l => l.Valor)))
            .OrderByDescending(k => k.Total)];
    }

    /// <summary>Competência medida há mais de 60 dias (contados do fim do mês).</summary>
    public bool Antigo(MesAcompanhado mes) => DiasDesde(Calendario.UmMesDepois(mes.Mes)) > LimiteCritico;

    public IReadOnlyList<MesAcompanhado> MesesAntigosEmAberto() => [.. Dados.Mensal.Where(m => Antigo(m) && m.Medido - m.Recebido > 1)];

    public int DiasDesde(DateOnly data) => Dados.Hoje.DayNumber - data.DayNumber;

    /// <summary>Colunas da esteira: na empresa (em preparação, falta protocolar) e no órgão (análise, empenho, pagamento).</summary>
    public static EtapaDaEsteira Etapa(MedicaoAReceber m)
    {
        var processo = (m.Processo ?? string.Empty).ToLowerInvariant();
        return processo.Contains("empenho", StringComparison.Ordinal) ? EtapaDaEsteira.AguardandoEmpenho
            : processo.Contains("pagamento", StringComparison.Ordinal) || m.IdStatus is 13 or 15 ? EtapaDaEsteira.AguardandoPagamento
            : m.Protocolada ? EtapaDaEsteira.EmAnalise
            : m.IdStatus is 2 or 3 or 12 ? EtapaDaEsteira.FaltaProtocolar
            : EtapaDaEsteira.EmPreparacao;
    }

    public static string? Inconsistencia(MedicaoAReceber m)
    {
        // A SOP já pagou (status do SIGSOP), mas o ERP não tem recebimento: a nota não foi lançada ou liquidada
        // (Paulo, 29/09/2026).
        if (Pago().IsMatch(m.Processo ?? string.Empty) && !(m.Recebido > 0.005m))
        {
            return $"a SOP já indica \"{m.Processo}\", mas o ERP não tem recebimento: falta lançar a nota e liquidar no ERP";
        }

        if (m.Orgao == ObraDoContrato.Prefeitura && m.Protocolada && m.Entrega is null)
        {
            return "está como protocolada, mas sem a data de entrega à prefeitura";
        }

        return m.Orgao != ObraDoContrato.Prefeitura && m.IdStatus is 13 or 15 or 17 && string.IsNullOrEmpty(m.Protocolo)
            ? $"está como \"{NomesDoAcompanhamento.Status(m.Status)}\", mas sem número de protocolo"
            : null;
    }

    [GeneratedRegex(@"\bpago\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Pago();

    private static int Peso(LinhaAReceber l) => l.Nivel == 2 ? 0 : l.SemData ? 1 : l.Nivel == 1 ? 2 : 3;

    // A carga inicial só vale quando não há mudança de verdade; entre iguais, a mais nova.
    private static ProcessoDeReajuste Processo(IReadOnlyList<LinhaAReceber> linhas)
    {
        var mudou = linhas.Select(l => l.Dados.Mudou)
            .OfType<UltimaMudanca>()
            .OrderBy(m => m.Carga)
            .ThenByDescending(m => m.Quando)
            .FirstOrDefault();
        var primeira = linhas[0].Dados;
        var chave = string.IsNullOrEmpty(primeira.Protocolo) ? "sem:" + primeira.Obra : primeira.Protocolo;
        return new(chave, primeira, [.. linhas.OrderBy(l => l.Dados.Competencia)], mudou);
    }

    private LinhaAReceber Analisar(MedicaoAReceber m)
    {
        var etapa = Etapa(m);
        var inconsistencia = Inconsistencia(m);
        if (etapa <= EtapaDaEsteira.FaltaProtocolar)
        {
            // Na empresa não há prazo (decisão do cliente): só se informa há quanto tempo foi medida.
            var medida = Math.Max(0, DiasDesde(Calendario.UmMesDepois(m.Competencia)));
            return new(m, etapa, 0, medida, false, $"medida há {medida} dias", $"medida há {medida}d", inconsistencia);
        }

        if ((m.Tramitou ?? m.Entrega) is not { } desde)
        {
            var texto = m.Orgao == ObraDoContrato.Prefeitura
                ? "sem data de entrega à prefeitura"
                : "a SOP não informa a data do último andamento";
            return new(m, etapa, 0, -1, true, texto, "sem data", inconsistencia);
        }

        var dias = DiasDesde(desde);
        var nivel = dias > LimiteCritico ? 2 : dias > LimiteDeAtencao ? 1 : 0;
        return new(m, etapa, nivel, dias, false, $"sem andamento há {dias} dias", $"{dias}d parada", inconsistencia);
    }
}
