namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>O que GET /api/tesouraria entrega (backend/app/rotas/tesouraria.py): só dados agregados.</summary>
/// <param name="CentroContrato">Centro (como vem nos títulos) → contrato.</param>
/// <param name="ErpAtualizado">Leitura mais antiga entre os dois ERPs.</param>
public sealed record DadosDaTesouraria(
    DateOnly Hoje,
    IReadOnlyList<ContaNaTesouraria> Contas,
    IReadOnlyList<EstoqueNaObra> Estoque,
    IReadOnlyList<ItemAReceber> Receber,
    IReadOnlyList<Vencido> Vencidos,
    IReadOnlyList<SemanaAPagar> PagarSemanas,
    IReadOnlyList<GrupoDeDespesa> PagarGrupos,
    IReadOnlyList<MesRealizado> Realizado,
    IReadOnlyList<SemanaRealizada> RealizadoSemanas,
    IReadOnlyList<TituloAPagar> Titulos,
    IReadOnlyList<SaidaDoMes> SaidasPorMes,
    IReadOnlyList<MedidoNoMes> Medido,
    IReadOnlyList<PontoDaCurva> CurvaDeRecebimento,
    IReadOnlyList<ValorDaObraNoMes> GastoDasObras,
    IReadOnlyList<ValorDaObraNoMes> MedidoDasObras,
    IReadOnlyDictionary<string, string> CentroContrato,
    IReadOnlyList<string> CentrosExcluidos,
    DateTimeOffset? ErpAtualizado);
