namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Uma obra no período, com os avisos de qualidade do dado (<c>linhaObra</c>).</summary>
public sealed record LinhaDaObra
{
    public required ContratoNoResultado Contrato { get; init; }

    public required decimal Receita { get; init; }

    public required Custos Custos { get; init; }

    public required BaseObra Base { get; init; }

    public required BaseObra BaseDosUltimos3 { get; init; }

    /// <summary>Margem sobre a base; nula quando indisponível.</summary>
    public required decimal? Margem { get; init; }

    public required decimal? MargemDepoisDoEscritorio { get; init; }

    public required decimal ResultadoDosUltimos3 { get; init; }

    public required decimal? MargemDosUltimos3 { get; init; }

    /// <summary>Medido sem reajustes sobre o contrato com aditivos; nulo sem valor cadastrado.</summary>
    public required decimal? Executado { get; init; }

    public required decimal MedidoSemReajustes { get; init; }

    public required IReadOnlyList<AvisoDaObra> Avisos { get; init; }

    public decimal Resultado => Receita - Custos.Total;

    public bool Bloqueada => Base.Bloqueada;

    public bool Confiavel => !Avisos.Any(a => a.TiraConfianca);

    public SituacaoDaTendencia Tendencia =>
        RegrasDoResultado.Tendencia(MargemDosUltimos3, Margem, BaseDosUltimos3.Bloqueada, Bloqueada);
}
