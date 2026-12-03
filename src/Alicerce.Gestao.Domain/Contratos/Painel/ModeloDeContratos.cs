using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <summary>
/// Porte de <c>modelo</c> (frontend/src/paginas/contratos/modelo.ts), o modelo único das telas de contratos
/// (Carteira e Por obra), com as mesmas regras do mockup aprovado (23/09/2026):
/// medido (bruto) = recebido (líquido) + a receber (líquido) + retenção (impostos retidos na nota).
/// Atraso só no órgão, pelo último andamento (SIGSOP / entrega à prefeitura / fim do mês medido): até 30 azul,
/// 31 a 60 laranja, mais de 60 vermelho. Sem protocolo: cinza, só informa há quanto tempo foi medida (o cliente
/// não quer prazo de protocolo). Contrato FINALIZADO com valor a receber = "concluído": fora da carteira e dos
/// alertas, mas o dinheiro continua no a receber.
/// </summary>
public sealed class ModeloDeContratos
{
    private readonly Dictionary<int, ObraDoContrato> _obras;
    private readonly Dictionary<int, ContratoAnalisado> _contratos;

    public ModeloDeContratos(DadosDeContratos dados)
    {
        Dados = dados;
        _obras = dados.Obras.ToDictionary(o => o.Id);
        var recebimentos = dados.Recebimentos.ToLookup(r => r.Medicao);
        Medicoes = [.. dados.Medicoes
            .Where(m => _obras.ContainsKey(m.Obra))
            .Select(m => Analisar(m, _obras[m.Obra], [.. recebimentos[m.Id]], dados.Hoje))];
        var porContrato = Medicoes.ToLookup(m => m.Obra.Contrato);
        var cidades = dados.Cidades.ToLookup(c => c.Contrato, c => c.Cidade);
        Contratos = [.. dados.Contratos.Select(k => Analisar(k, [.. porContrato[k.Id]], [.. cidades[k.Id]]))];
        _contratos = Contratos.ToDictionary(k => k.Id);
    }

    public DadosDeContratos Dados { get; }

    public IReadOnlyList<MedicaoAnalisada> Medicoes { get; }

    public IReadOnlyList<ContratoAnalisado> Contratos { get; }

    public ObraDoContrato Obra(int id) => _obras[id];

    public ContratoAnalisado? Contrato(int id) => _contratos.GetValueOrDefault(id);

    private static MedicaoAnalisada Analisar(
        MedicaoLancada m, ObraDoContrato obra, IReadOnlyList<RecebimentoDaMedicao> recebimentos, DateOnly hoje)
    {
        var liquido = m.Bruto - m.Retencao;
        var recebido = m.Paga ? liquido : Math.Min(liquido, m.RecebidoErp ?? 0);
        var pendente = m.Pendente ?? 0;
        var noOrgao = m.Protocolada || Preenchido(m.Processo) || (m.Tipo == TipoDeMedicao.Reajuste && Preenchido(m.Protocolo));
        var desde = m.Tramitou ?? m.Entrega ?? Calendario.UmMesDepois(m.Competencia);
        var dias = Math.Max(0, hoje.DayNumber - desde.DayNumber);
        var nivel = pendente == 0 || !noOrgao ? 0 : dias > 60 ? 3 : dias > 30 ? 2 : 1;
        var processo = (m.Processo ?? string.Empty).ToLowerInvariant();
        var etapa = pendente == 0 ? EtapasDaMedicao.Recebida
            : m.Tipo == TipoDeMedicao.Reajuste ? EtapasDaMedicao.Reajuste
            : processo.Contains("empenho", StringComparison.Ordinal) ? EtapasDaMedicao.Empenho
            : processo.Contains("pagamento", StringComparison.Ordinal) ? EtapasDaMedicao.Pagamento
            : noOrgao ? EtapasDaMedicao.NoOrgao
            : m.Status.Contains("Protocolo", StringComparison.Ordinal) ? EtapasDaMedicao.FaltaProtocolar
            : EtapasDaMedicao.EmPreparacao;
        var quando = !noOrgao ? $"medida há {dias}d" : m.Tramitou is not null ? $"sem andamento há {dias}d" : $"há {dias}d (estimado)";
        return new(m, obra, liquido, recebido, pendente, noOrgao, dias, nivel, etapa, recebimentos, quando);
    }

    private static ContratoAnalisado Analisar(
        ContratoCadastrado k, IReadOnlyList<MedicaoAnalisada> medicoes, IReadOnlyList<string> cidades)
    {
        var medido = medicoes.Sum(m => m.Dados.Bruto);
        var reajustes = medicoes.Where(m => m.Reajuste).Sum(m => m.Dados.Bruto);
        var valor = k.Valor ?? 0;
        var temValor = valor > 0;
        var ativo = k.Situacao == ContratoCadastrado.Ativa;
        var total = temValor ? valor + (k.Aditivo ?? 0) + reajustes : 0;
        var recebido = medicoes.Sum(m => m.Recebido);
        var aReceber = medicoes.Sum(m => m.Pendente);
        var retencao = medicoes.Sum(m => m.Dados.Retencao);
        var semValor = ativo && !temValor && medido > 0;
        var acima = ativo && temValor && medido > total * 1.001m;
        var reajusteMaior = ativo && temValor && reajustes > valor;
        var alerta = semValor ? "valor do contrato não cadastrado"
            : reajusteMaior ? $"reajuste ({Moeda.Compacto(reajustes)}) maior que o contrato ({Moeda.Compacto(valor)}) — conferir"
            : acima ? $"medido passa o contrato em {Moeda.Compacto(medido - total)} — falta aditivo?"
            : null;
        return new(
            k, medicoes, medido, reajustes, total, recebido, aReceber, retencao,
            temValor && ativo ? Math.Max(0, total - medido) : null,
            semValor, acima, reajusteMaior, ativo && medido == 0 && temValor, !ativo && aReceber > 0, alerta, cidades);
    }

    private static bool Preenchido(string? texto) => !string.IsNullOrEmpty(texto);
}
